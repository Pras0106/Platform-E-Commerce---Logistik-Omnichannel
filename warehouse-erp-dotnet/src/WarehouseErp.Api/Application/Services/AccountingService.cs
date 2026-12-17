using Microsoft.EntityFrameworkCore;
using WarehouseErp.Api.Application.DTOs;
using WarehouseErp.Api.Domain.Constants;
using WarehouseErp.Api.Domain.Entities;
using WarehouseErp.Api.Domain.Exceptions;
using WarehouseErp.Api.Infrastructure.Data;

namespace WarehouseErp.Api.Application.Services;

public interface IAccountingService
{
    List<JournalEntry> BuildSalesJournalEntries(
        string referenceNo,
        string debitAccountCode,
        decimal subTotal,
        decimal taxAmount,
        decimal grandTotal,
        string description,
        DateTimeOffset recordedAt);

    Task<B2bInvoiceDto> CreateB2bInvoiceAsync(CreateB2bInvoiceRequest request, CancellationToken ct = default);
    Task<List<B2bInvoiceDto>> GetInvoicesAsync(CancellationToken ct = default);
    Task<List<JournalEntryDto>> GetJournalEntriesAsync(string? referenceNo = null, CancellationToken ct = default);
}

public class AccountingService : IAccountingService
{
    private readonly ApplicationDbContext _db;

    public AccountingService(ApplicationDbContext db)
    {
        _db = db;
    }

    public List<JournalEntry> BuildSalesJournalEntries(
        string referenceNo,
        string debitAccountCode,
        decimal subTotal,
        decimal taxAmount,
        decimal grandTotal,
        string description,
        DateTimeOffset recordedAt)
    {
        if (subTotal + taxAmount != grandTotal)
        {
            throw new DomainValidationException(
                $"Unbalanced sales amounts: SubTotal ({subTotal}) + Tax ({taxAmount}) != GrandTotal ({grandTotal}).");
        }

        var entries = new List<JournalEntry>
        {
            new()
            {
                ReferenceNo = referenceNo,
                AccountCode = debitAccountCode,
                Debit = grandTotal,
                Credit = 0m,
                Description = description,
                RecordedAt = recordedAt
            },
            new()
            {
                ReferenceNo = referenceNo,
                AccountCode = AccountCodes.SalesRevenue,
                Debit = 0m,
                Credit = subTotal,
                Description = $"Sales Revenue - {description}",
                RecordedAt = recordedAt
            },
            new()
            {
                ReferenceNo = referenceNo,
                AccountCode = AccountCodes.TaxPayable,
                Debit = 0m,
                Credit = taxAmount,
                Description = $"PPN 11% Tax Payable - {description}",
                RecordedAt = recordedAt
            }
        };

        var totalDebit = entries.Sum(e => e.Debit);
        var totalCredit = entries.Sum(e => e.Credit);
        if (totalDebit != totalCredit)
        {
            throw new DomainValidationException($"Double-entry invariant violated: Debit {totalDebit} != Credit {totalCredit}.");
        }

        return entries;
    }

    public async Task<B2bInvoiceDto> CreateB2bInvoiceAsync(CreateB2bInvoiceRequest request, CancellationToken ct = default)
    {
        var status = string.IsNullOrWhiteSpace(request.Status)
            ? InvoiceStatus.Issued
            : request.Status.Trim().ToUpperInvariant();

        if (!InvoiceStatus.All.Contains(status))
        {
            throw new DomainValidationException($"Invalid invoice status '{status}'. Allowed: {string.Join(", ", InvoiceStatus.All)}.");
        }

        var subTotal = Math.Round(request.SubTotal, 2, MidpointRounding.AwayFromZero);
        var taxAmount = Math.Round(subTotal * TaxRates.PpnRate, 2, MidpointRounding.AwayFromZero);
        var grandTotal = subTotal + taxAmount;
        var now = DateTimeOffset.UtcNow;
        var invoiceNumber = $"INV-B2B-{now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

        var invoice = new B2bInvoice
        {
            InvoiceNumber = invoiceNumber,
            ClientCompanyName = request.ClientCompanyName.Trim(),
            ExternalOrderRef = request.ExternalOrderRef?.Trim(),
            SubTotal = subTotal,
            TaxAmount = taxAmount,
            GrandTotal = grandTotal,
            Status = status,
            IssuedAt = now
        };

        _db.B2bInvoices.Add(invoice);

        if (status is InvoiceStatus.Issued or InvoiceStatus.Paid)
        {
            var debitAccount = status == InvoiceStatus.Paid
                ? AccountCodes.Cash
                : AccountCodes.AccountsReceivable;

            var journals = BuildSalesJournalEntries(
                invoiceNumber,
                debitAccount,
                subTotal,
                taxAmount,
                grandTotal,
                $"B2B Invoice ({status}) - {invoice.ClientCompanyName}",
                now);

            _db.JournalEntries.AddRange(journals);
        }

        await _db.SaveChangesAsync(ct);

        return new B2bInvoiceDto(
            invoice.Id,
            invoice.InvoiceNumber,
            invoice.ClientCompanyName,
            invoice.ExternalOrderRef,
            invoice.SubTotal,
            invoice.TaxAmount,
            invoice.GrandTotal,
            invoice.Status,
            invoice.IssuedAt);
    }

    public async Task<List<B2bInvoiceDto>> GetInvoicesAsync(CancellationToken ct = default)
    {
        return await _db.B2bInvoices
            .AsNoTracking()
            .OrderByDescending(i => i.IssuedAt)
            .Select(i => new B2bInvoiceDto(
                i.Id,
                i.InvoiceNumber,
                i.ClientCompanyName,
                i.ExternalOrderRef,
                i.SubTotal,
                i.TaxAmount,
                i.GrandTotal,
                i.Status,
                i.IssuedAt))
            .ToListAsync(ct);
    }

    public async Task<List<JournalEntryDto>> GetJournalEntriesAsync(string? referenceNo = null, CancellationToken ct = default)
    {
        var query = _db.JournalEntries.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(referenceNo))
        {
            query = query.Where(j => j.ReferenceNo == referenceNo.Trim());
        }

        return await query
            .OrderByDescending(j => j.RecordedAt)
            .Take(200)
            .Select(j => new JournalEntryDto(
                j.Id,
                j.ReferenceNo,
                j.AccountCode,
                j.Debit,
                j.Credit,
                j.Description,
                j.RecordedAt))
            .ToListAsync(ct);
    }
}
