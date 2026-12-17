using Microsoft.EntityFrameworkCore;
using WarehouseErp.Api.Application.DTOs;
using WarehouseErp.Api.Domain.Constants;
using WarehouseErp.Api.Domain.Entities;
using WarehouseErp.Api.Domain.Exceptions;
using WarehouseErp.Api.Infrastructure.Data;

namespace WarehouseErp.Api.Application.Services;

public record StockDeductionLine(string Sku, int Quantity);

public record DeductedItemSnapshot(
    string Sku,
    string ProductName,
    decimal UnitPrice,
    int QuantityDeducted,
    int RemainingAvailable);

public interface IInventoryService
{
    Task<List<InventoryItemDto>> GetAllAsync(CancellationToken ct = default);
    Task<InventoryItemDto> GetBySkuAsync(string sku, CancellationToken ct = default);
    Task<InventoryItemDto> SyncSkuAsync(SyncSkuRequest request, CancellationToken ct = default);
    Task<List<DeductedItemSnapshot>> DeductStockWithRetryAsync(
        IReadOnlyList<StockDeductionLine> lines,
        Func<ApplicationDbContext, List<DeductedItemSnapshot>, Task>? beforeSaveAsync = null,
        CancellationToken ct = default);
    Task<AllocateInventoryResponse> AllocateForOrderAsync(AllocateInventoryRequest request, CancellationToken ct = default);
}

public class InventoryService : IInventoryService
{
    public const int MaxConcurrencyRetries = 3;
    private readonly ApplicationDbContext _db;

    public InventoryService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<InventoryItemDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.InventoryItems
            .AsNoTracking()
            .Include(i => i.Warehouse)
            .OrderBy(i => i.Sku)
            .Select(i => new InventoryItemDto(
                i.Id,
                i.Warehouse != null ? i.Warehouse.Code : string.Empty,
                i.Warehouse != null ? i.Warehouse.Name : string.Empty,
                i.Sku,
                i.ProductName,
                i.UnitPrice,
                i.QuantityOnHand,
                i.QuantityReserved,
                i.QuantityOnHand - i.QuantityReserved))
            .ToListAsync(ct);
    }

    public async Task<InventoryItemDto> GetBySkuAsync(string sku, CancellationToken ct = default)
    {
        var normalizedSku = sku.Trim().ToUpperInvariant();
        var item = await _db.InventoryItems
            .AsNoTracking()
            .Include(i => i.Warehouse)
            .FirstOrDefaultAsync(i => i.Sku == normalizedSku, ct)
            ?? throw new NotFoundException($"SKU '{normalizedSku}' not found in warehouse inventory.");

        return MapToDto(item);
    }

    public async Task<InventoryItemDto> SyncSkuAsync(SyncSkuRequest request, CancellationToken ct = default)
    {
        var normalizedSku = request.Sku.Trim().ToUpperInvariant();
        var warehouseCode = string.IsNullOrWhiteSpace(request.WarehouseCode)
            ? "WH-JKT-01"
            : request.WarehouseCode.Trim().ToUpperInvariant();

        var warehouse = await _db.Warehouses
            .FirstOrDefaultAsync(w => w.Code == warehouseCode, ct)
            ?? await _db.Warehouses.FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException($"Warehouse '{warehouseCode}' not found.");

        var existing = await _db.InventoryItems
            .Include(i => i.Warehouse)
            .FirstOrDefaultAsync(i => i.Sku == normalizedSku, ct);

        if (existing is null)
        {
            existing = new InventoryItem
            {
                WarehouseId = warehouse.Id,
                Warehouse = warehouse,
                Sku = normalizedSku,
                ProductName = request.ProductName.Trim(),
                UnitPrice = request.UnitPrice,
                QuantityOnHand = Math.Max(0, request.InitialQuantity ?? 0),
                QuantityReserved = 0
            };
            _db.InventoryItems.Add(existing);
        }
        else
        {
            existing.ProductName = request.ProductName.Trim();
            existing.UnitPrice = request.UnitPrice;
            if (request.InitialQuantity.HasValue && request.InitialQuantity.Value >= 0)
            {
                existing.QuantityOnHand = request.InitialQuantity.Value;
            }
        }

        await _db.SaveChangesAsync(ct);
        return MapToDto(existing);
    }

    public async Task<List<DeductedItemSnapshot>> DeductStockWithRetryAsync(
        IReadOnlyList<StockDeductionLine> lines,
        Func<ApplicationDbContext, List<DeductedItemSnapshot>, Task>? beforeSaveAsync = null,
        CancellationToken ct = default)
    {
        if (lines.Count == 0)
        {
            throw new DomainValidationException("At least one SKU line is required.");
        }

        // Aggregate duplicate SKUs in the same request to avoid double-tracking issues
        var groupedLines = lines
            .GroupBy(l => l.Sku.Trim().ToUpperInvariant())
            .Select(g => new StockDeductionLine(g.Key, g.Sum(x => x.Quantity)))
            .ToList();

        foreach (var line in groupedLines)
        {
            if (line.Quantity <= 0)
            {
                throw new DomainValidationException($"Quantity for SKU '{line.Sku}' must be greater than zero.");
            }
        }

        for (var attempt = 1; attempt <= MaxConcurrencyRetries; attempt++)
        {
            // Clear tracked entities before each attempt so fresh RowVersion & quantities are loaded
            _db.ChangeTracker.Clear();

            var skus = groupedLines.Select(l => l.Sku).ToList();
            var items = await _db.InventoryItems
                .Where(i => skus.Contains(i.Sku))
                .ToDictionaryAsync(i => i.Sku, ct);

            var snapshots = new List<DeductedItemSnapshot>(groupedLines.Count);

            foreach (var line in groupedLines)
            {
                if (!items.TryGetValue(line.Sku, out var item))
                {
                    throw new NotFoundException($"SKU '{line.Sku}' not found in warehouse inventory.");
                }

                var available = item.QuantityOnHand - item.QuantityReserved;
                if (available < line.Quantity)
                {
                    throw new InsufficientStockException(line.Sku, line.Quantity, available);
                }

                item.QuantityOnHand -= line.Quantity;

                snapshots.Add(new DeductedItemSnapshot(
                    item.Sku,
                    item.ProductName,
                    item.UnitPrice,
                    line.Quantity,
                    item.QuantityOnHand - item.QuantityReserved));
            }

            if (beforeSaveAsync is not null)
            {
                await beforeSaveAsync(_db, snapshots);
            }

            try
            {
                await _db.SaveChangesAsync(ct);
                return snapshots;
            }
            catch (DbUpdateConcurrencyException) when (attempt < MaxConcurrencyRetries)
            {
                // Optimistic concurrency conflict detected: retry with fresh RowVersion
                _db.ChangeTracker.Clear();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new ConcurrencyConflictException(
                    $"Concurrency conflict while updating stock after {MaxConcurrencyRetries} attempts. Please retry.");
            }
        }

        throw new ConcurrencyConflictException(
            $"Concurrency conflict while updating stock after {MaxConcurrencyRetries} attempts.");
    }

    public async Task<AllocateInventoryResponse> AllocateForOrderAsync(
        AllocateInventoryRequest request,
        CancellationToken ct = default)
    {
        var deductionLines = request.Items
            .Select(i => new StockDeductionLine(i.Sku, i.Quantity))
            .ToList();

        var courierId = string.IsNullOrWhiteSpace(request.AssignedCourierId)
            ? "COURIER-01"
            : request.AssignedCourierId.Trim();

        var trackingNumber = $"TRK-{DateTimeOffset.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

        Shipment? createdShipment = null;

        var snapshots = await DeductStockWithRetryAsync(
            deductionLines,
            beforeSaveAsync: (db, _) =>
            {
                createdShipment = new Shipment
                {
                    TrackingNumber = trackingNumber,
                    OrderReference = request.OrderReference.Trim(),
                    RecipientName = request.RecipientName.Trim(),
                    DestinationAddress = request.DestinationAddress.Trim(),
                    AssignedCourierId = courierId,
                    Status = ShipmentStatus.ReadyForPickup,
                    UpdatedAt = DateTimeOffset.UtcNow
                };
                db.Shipments.Add(createdShipment);
                return Task.CompletedTask;
            },
            ct);

        return new AllocateInventoryResponse(
            request.OrderReference.Trim(),
            createdShipment!.TrackingNumber,
            createdShipment.Status,
            createdShipment.AssignedCourierId,
            snapshots.Select(s => new AllocatedLineResult(s.Sku, s.QuantityDeducted, s.RemainingAvailable)).ToList());
    }

    private static InventoryItemDto MapToDto(InventoryItem item) => new(
        item.Id,
        item.Warehouse?.Code ?? string.Empty,
        item.Warehouse?.Name ?? string.Empty,
        item.Sku,
        item.ProductName,
        item.UnitPrice,
        item.QuantityOnHand,
        item.QuantityReserved,
        item.QuantityOnHand - item.QuantityReserved);
}
