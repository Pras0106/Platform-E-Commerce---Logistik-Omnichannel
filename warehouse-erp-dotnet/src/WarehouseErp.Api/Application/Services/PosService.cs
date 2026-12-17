using WarehouseErp.Api.Application.DTOs;
using WarehouseErp.Api.Domain.Constants;
using WarehouseErp.Api.Domain.Entities;
using WarehouseErp.Api.Domain.Exceptions;

namespace WarehouseErp.Api.Application.Services;

public interface IPosService
{
    Task<PosCheckoutResponse> CheckoutAsync(PosCheckoutRequest request, CancellationToken ct = default);
}

public class PosService : IPosService
{
    private readonly IInventoryService _inventoryService;
    private readonly IAccountingService _accountingService;

    public PosService(IInventoryService inventoryService, IAccountingService accountingService)
    {
        _inventoryService = inventoryService;
        _accountingService = accountingService;
    }

    public async Task<PosCheckoutResponse> CheckoutAsync(PosCheckoutRequest request, CancellationToken ct = default)
    {
        var lines = request.Items
            .Select(i => new StockDeductionLine(i.Sku, i.Quantity))
            .ToList();

        var now = DateTimeOffset.UtcNow;
        var receiptNumber = $"POS-{now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

        decimal subTotal = 0m;
        decimal taxAmount = 0m;
        decimal grandTotal = 0m;
        var posLines = new List<PosCheckoutLineDto>();
        var createdJournals = new List<JournalEntry>();

        await _inventoryService.DeductStockWithRetryAsync(
            lines,
            beforeSaveAsync: (db, snapshots) =>
            {
                posLines = snapshots.Select(s =>
                {
                    var lineTotal = Math.Round(s.UnitPrice * s.QuantityDeducted, 2, MidpointRounding.AwayFromZero);
                    return new PosCheckoutLineDto(s.Sku, s.ProductName, s.QuantityDeducted, s.UnitPrice, lineTotal);
                }).ToList();

                subTotal = posLines.Sum(l => l.LineTotal);
                taxAmount = Math.Round(subTotal * TaxRates.PpnRate, 2, MidpointRounding.AwayFromZero);
                grandTotal = subTotal + taxAmount;

                if (request.CashTendered < grandTotal)
                {
                    throw new DomainValidationException(
                        $"Insufficient cash tendered ({request.CashTendered:N2}) for Grand Total ({grandTotal:N2}).");
                }

                var cashier = string.IsNullOrWhiteSpace(request.CashierName) ? "POS-CASHIER" : request.CashierName.Trim();
                createdJournals = _accountingService.BuildSalesJournalEntries(
                    receiptNumber,
                    AccountCodes.Cash,
                    subTotal,
                    taxAmount,
                    grandTotal,
                    $"POS Sale ({cashier}) - {receiptNumber}",
                    now);

                db.JournalEntries.AddRange(createdJournals);
                return Task.CompletedTask;
            },
            ct);

        var changeAmount = request.CashTendered - grandTotal;

        var journalDtos = createdJournals.Select(j => new JournalEntryDto(
            j.Id,
            j.ReferenceNo,
            j.AccountCode,
            j.Debit,
            j.Credit,
            j.Description,
            j.RecordedAt)).ToList();

        return new PosCheckoutResponse(
            receiptNumber,
            subTotal,
            taxAmount,
            grandTotal,
            request.CashTendered,
            changeAmount,
            now,
            posLines,
            journalDtos);
    }
}
