using Microsoft.EntityFrameworkCore;
using WarehouseErp.Api.Application.DTOs;
using WarehouseErp.Api.Application.Services;
using WarehouseErp.Api.Domain.Constants;
using WarehouseErp.Api.Domain.Entities;
using WarehouseErp.Api.Domain.Exceptions;
using WarehouseErp.Api.Infrastructure.Data;
using Xunit;

namespace WarehouseErp.Tests;

public class InventoryConcurrencyTests
{
    private sealed class ConcurrencySimulatingDbContext : ApplicationDbContext
    {
        private int _remainingFailuresToSimulate;

        public int SaveChangesAttempts { get; private set; }

        public ConcurrencySimulatingDbContext(
            DbContextOptions<ApplicationDbContext> options,
            int failuresToSimulate) : base(options)
        {
            _remainingFailuresToSimulate = failuresToSimulate;
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveChangesAttempts++;
            if (_remainingFailuresToSimulate > 0)
            {
                _remainingFailuresToSimulate--;
                throw new DbUpdateConcurrencyException("Simulated optimistic concurrency conflict on RowVersion.");
            }
            return base.SaveChangesAsync(cancellationToken);
        }
    }

    private static DbContextOptions<ApplicationDbContext> CreateInMemoryOptions() =>
        new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

    private static async Task SeedSingleItemAsync(ApplicationDbContext db, string sku, int qtyOnHand, int qtyReserved = 0)
    {
        var warehouse = new Warehouse
        {
            Code = "WH-TEST-01",
            Name = "Test Warehouse",
            City = "Jakarta"
        };
        db.Warehouses.Add(warehouse);
        db.InventoryItems.Add(new InventoryItem
        {
            WarehouseId = warehouse.Id,
            Sku = sku,
            ProductName = "Test Electronic Device",
            UnitPrice = 1000000m,
            QuantityOnHand = qtyOnHand,
            QuantityReserved = qtyReserved,
            RowVersion = new byte[] { 1, 0, 0, 0, 0, 0, 0, 1 }
        });
        await db.SaveChangesAsync();
    }

    [Fact]
    public async Task DeductStockWithRetry_Succeeds_WhenTransientConcurrencyConflictResolvesWithinMaxRetries()
    {
        var options = CreateInMemoryOptions();
        await using (var setupDb = new ApplicationDbContext(options))
        {
            await SeedSingleItemAsync(setupDb, "ELEC-LAPTOP-001", qtyOnHand: 10);
        }

        // Simulate 2 transient concurrency conflicts; 3rd attempt should succeed
        await using var testDb = new ConcurrencySimulatingDbContext(options, failuresToSimulate: 2);
        var service = new InventoryService(testDb);

        var result = await service.DeductStockWithRetryAsync(new[]
        {
            new StockDeductionLine("ELEC-LAPTOP-001", 3)
        });

        Assert.Equal(3, testDb.SaveChangesAttempts);
        Assert.Single(result);
        Assert.Equal(7, result[0].RemainingAvailable);
    }

    [Fact]
    public async Task DeductStockWithRetry_ThrowsConcurrencyConflictException_WhenMaxRetriesExhausted()
    {
        var options = CreateInMemoryOptions();
        await using (var setupDb = new ApplicationDbContext(options))
        {
            await SeedSingleItemAsync(setupDb, "ELEC-LAPTOP-001", qtyOnHand: 10);
        }

        // Simulate 3 consecutive conflicts (exceeding max 3 retries)
        await using var testDb = new ConcurrencySimulatingDbContext(options, failuresToSimulate: 3);
        var service = new InventoryService(testDb);

        await Assert.ThrowsAsync<ConcurrencyConflictException>(() =>
            service.DeductStockWithRetryAsync(new[]
            {
                new StockDeductionLine("ELEC-LAPTOP-001", 2)
            }));

        Assert.Equal(InventoryService.MaxConcurrencyRetries, testDb.SaveChangesAttempts);
    }

    [Fact]
    public async Task DeductStockWithRetry_ThrowsInsufficientStockException_ToPreventOverselling()
    {
        var options = CreateInMemoryOptions();
        await using (var db = new ApplicationDbContext(options))
        {
            await SeedSingleItemAsync(db, "ELEC-MON-002", qtyOnHand: 5, qtyReserved: 2);
        }

        await using var testDb = new ApplicationDbContext(options);
        var service = new InventoryService(testDb);

        // Available = 5 - 2 = 3; requesting 4 must be rejected
        var ex = await Assert.ThrowsAsync<InsufficientStockException>(() =>
            service.DeductStockWithRetryAsync(new[]
            {
                new StockDeductionLine("ELEC-MON-002", 4)
            }));

        Assert.Equal("ELEC-MON-002", ex.Sku);
        Assert.Equal(4, ex.Requested);
        Assert.Equal(3, ex.Available);
    }

    [Fact]
    public async Task PosCheckout_WritesBalancedDoubleEntryJournals_With11PercentPpn()
    {
        var options = CreateInMemoryOptions();
        await using (var db = new ApplicationDbContext(options))
        {
            await SeedSingleItemAsync(db, "ELEC-KB-003", qtyOnHand: 10);
        }

        await using var testDb = new ApplicationDbContext(options);
        var inventoryService = new InventoryService(testDb);
        var accountingService = new AccountingService(testDb);
        var posService = new PosService(inventoryService, accountingService);

        // 2 units * 1,000,000 = 2,000,000 SubTotal; PPN 11% = 220,000; GrandTotal = 2,220,000
        var response = await posService.CheckoutAsync(new PosCheckoutRequest(
            CashierName: "Kasir-01",
            CashTendered: 2500000m,
            Items: new List<PosCheckoutItemRequest>
            {
                new("ELEC-KB-003", 2)
            }));

        Assert.Equal(2000000m, response.SubTotal);
        Assert.Equal(220000m, response.TaxAmount);
        Assert.Equal(2220000m, response.GrandTotal);
        Assert.Equal(280000m, response.ChangeAmount);

        var journals = await testDb.JournalEntries.ToListAsync();
        Assert.Equal(3, journals.Count);
        Assert.Equal(journals.Sum(j => j.Debit), journals.Sum(j => j.Credit));
        Assert.Contains(journals, j => j.AccountCode == AccountCodes.Cash && j.Debit == 2220000m);
        Assert.Contains(journals, j => j.AccountCode == AccountCodes.SalesRevenue && j.Credit == 2000000m);
        Assert.Contains(journals, j => j.AccountCode == AccountCodes.TaxPayable && j.Credit == 220000m);
    }
}
