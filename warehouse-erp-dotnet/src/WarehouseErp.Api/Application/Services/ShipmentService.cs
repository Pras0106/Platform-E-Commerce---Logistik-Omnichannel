using Microsoft.EntityFrameworkCore;
using WarehouseErp.Api.Application.DTOs;
using WarehouseErp.Api.Domain.Constants;
using WarehouseErp.Api.Domain.Entities;
using WarehouseErp.Api.Domain.Exceptions;
using WarehouseErp.Api.Infrastructure.Data;

namespace WarehouseErp.Api.Application.Services;

public interface IShipmentService
{
    Task<List<ShipmentDto>> GetAssignedShipmentsAsync(string courierId, CancellationToken ct = default);
    Task<ShipmentDto> UpdateStatusAsync(string trackingNumber, UpdateShipmentStatusRequest request, CancellationToken ct = default);
    Task<CourierLocationDto> RecordTelemetryAsync(string trackingNumber, TelemetryRequest request, CancellationToken ct = default);
    Task<List<CourierLocationDto>> GetTelemetryAsync(string trackingNumber, CancellationToken ct = default);
}

public class ShipmentService : IShipmentService
{
    private readonly ApplicationDbContext _db;

    public ShipmentService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<ShipmentDto>> GetAssignedShipmentsAsync(string courierId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(courierId))
        {
            throw new DomainValidationException("courierId query parameter is required.");
        }

        var normalizedCourier = courierId.Trim();

        var shipments = await _db.Shipments
            .AsNoTracking()
            .Include(s => s.Locations)
            .Where(s => s.AssignedCourierId == normalizedCourier)
            .OrderByDescending(s => s.UpdatedAt)
            .ToListAsync(ct);

        return shipments.Select(MapToDto).ToList();
    }

    public async Task<ShipmentDto> UpdateStatusAsync(
        string trackingNumber,
        UpdateShipmentStatusRequest request,
        CancellationToken ct = default)
    {
        var normalizedTracking = trackingNumber.Trim();
        var newStatus = request.Status.Trim().ToUpperInvariant();

        if (!ShipmentStatus.All.Contains(newStatus))
        {
            throw new DomainValidationException(
                $"Invalid shipment status '{newStatus}'. Allowed: {string.Join(", ", ShipmentStatus.All)}.");
        }

        var shipment = await _db.Shipments
            .Include(s => s.Locations)
            .FirstOrDefaultAsync(s => s.TrackingNumber == normalizedTracking, ct)
            ?? throw new NotFoundException($"Shipment '{normalizedTracking}' not found.");

        shipment.Status = newStatus;
        shipment.UpdatedAt = DateTimeOffset.UtcNow;

        await _db.SaveChangesAsync(ct);

        return MapToDto(shipment);
    }

    public async Task<CourierLocationDto> RecordTelemetryAsync(
        string trackingNumber,
        TelemetryRequest request,
        CancellationToken ct = default)
    {
        var normalizedTracking = trackingNumber.Trim();
        var shipment = await _db.Shipments
            .FirstOrDefaultAsync(s => s.TrackingNumber == normalizedTracking, ct)
            ?? throw new NotFoundException($"Shipment '{normalizedTracking}' not found.");

        var location = new CourierLocation
        {
            CourierId = request.CourierId.Trim(),
            ShipmentId = shipment.Id,
            Latitude = Math.Round(request.Latitude, 6),
            Longitude = Math.Round(request.Longitude, 6),
            RecordedAt = DateTimeOffset.UtcNow
        };

        _db.CourierLocations.Add(location);
        await _db.SaveChangesAsync(ct);

        return new CourierLocationDto(
            location.Id,
            location.CourierId,
            location.ShipmentId,
            location.Latitude,
            location.Longitude,
            location.RecordedAt);
    }

    public async Task<List<CourierLocationDto>> GetTelemetryAsync(string trackingNumber, CancellationToken ct = default)
    {
        var normalizedTracking = trackingNumber.Trim();
        var shipment = await _db.Shipments
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.TrackingNumber == normalizedTracking, ct)
            ?? throw new NotFoundException($"Shipment '{normalizedTracking}' not found.");

        return await _db.CourierLocations
            .AsNoTracking()
            .Where(l => l.ShipmentId == shipment.Id)
            .OrderByDescending(l => l.RecordedAt)
            .Take(50)
            .Select(l => new CourierLocationDto(
                l.Id,
                l.CourierId,
                l.ShipmentId,
                l.Latitude,
                l.Longitude,
                l.RecordedAt))
            .ToListAsync(ct);
    }

    private static ShipmentDto MapToDto(Shipment s)
    {
        var latest = s.Locations
            .OrderByDescending(l => l.RecordedAt)
            .Select(l => new CourierLocationDto(
                l.Id,
                l.CourierId,
                l.ShipmentId,
                l.Latitude,
                l.Longitude,
                l.RecordedAt))
            .FirstOrDefault();

        return new ShipmentDto(
            s.Id,
            s.TrackingNumber,
            s.OrderReference,
            s.RecipientName,
            s.DestinationAddress,
            s.AssignedCourierId,
            s.Status,
            s.UpdatedAt,
            latest);
    }
}
