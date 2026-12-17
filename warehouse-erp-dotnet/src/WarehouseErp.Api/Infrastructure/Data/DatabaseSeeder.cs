using Microsoft.EntityFrameworkCore;
using WarehouseErp.Api.Domain.Constants;
using WarehouseErp.Api.Domain.Entities;

namespace WarehouseErp.Api.Infrastructure.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db, CancellationToken ct = default)
    {
        if (!await db.Warehouses.AnyAsync(ct))
        {
            var mainWarehouse = new Warehouse
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111101"),
                Code = "WH-JKT-01",
                Name = "Gudang Utama Jakarta",
                City = "Jakarta"
            };
            db.Warehouses.Add(mainWarehouse);

            var items = new List<InventoryItem>
            {
                new()
                {
                    WarehouseId = mainWarehouse.Id,
                    Sku = "ELEC-LAPTOP-001",
                    ProductName = "ProBook Ultra 14\" i7 16GB/512GB",
                    UnitPrice = 14500000m,
                    QuantityOnHand = 20,
                    QuantityReserved = 0
                },
                new()
                {
                    WarehouseId = mainWarehouse.Id,
                    Sku = "ELEC-MON-002",
                    ProductName = "UltraSharp 27\" 4K USB-C Monitor",
                    UnitPrice = 6250000m,
                    QuantityOnHand = 25,
                    QuantityReserved = 0
                },
                new()
                {
                    WarehouseId = mainWarehouse.Id,
                    Sku = "ELEC-KB-003",
                    ProductName = "Keychron K8 Pro Mechanical Keyboard",
                    UnitPrice = 1450000m,
                    QuantityOnHand = 40,
                    QuantityReserved = 0
                },
                new()
                {
                    WarehouseId = mainWarehouse.Id,
                    Sku = "ELEC-MOUSE-004",
                    ProductName = "Logi MX Master 3S Wireless Mouse",
                    UnitPrice = 1650000m,
                    QuantityOnHand = 35,
                    QuantityReserved = 0
                },
                new()
                {
                    WarehouseId = mainWarehouse.Id,
                    Sku = "ELEC-SSD-005",
                    ProductName = "Samsung 990 Pro NVMe SSD 1TB",
                    UnitPrice = 1950000m,
                    QuantityOnHand = 50,
                    QuantityReserved = 0
                },
                new()
                {
                    WarehouseId = mainWarehouse.Id,
                    Sku = "ELEC-HEADSET-006",
                    ProductName = "Sony WH-1000XM5 ANC Headphones",
                    UnitPrice = 4990000m,
                    QuantityOnHand = 18,
                    QuantityReserved = 0
                },
                new()
                {
                    WarehouseId = mainWarehouse.Id,
                    Sku = "ELEC-ROUTER-007",
                    ProductName = "Asus RT-AX86U Pro WiFi 6 Router",
                    UnitPrice = 3750000m,
                    QuantityOnHand = 15,
                    QuantityReserved = 0
                }
            };

            db.InventoryItems.AddRange(items);
        }

        if (!await db.Shipments.AnyAsync(ct))
        {
            var shipment1 = new Shipment
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222201"),
                TrackingNumber = "TRK-2026-0001",
                OrderReference = "ORD-2026-1001",
                RecipientName = "Budi Santoso",
                DestinationAddress = "Jl. Jend. Sudirman Kav. 52-53, Jakarta Selatan",
                AssignedCourierId = "COURIER-01",
                Status = ShipmentStatus.ReadyForPickup,
                UpdatedAt = DateTimeOffset.UtcNow.AddMinutes(-30)
            };

            var shipment2 = new Shipment
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222202"),
                TrackingNumber = "TRK-2026-0002",
                OrderReference = "ORD-2026-1002",
                RecipientName = "Siti Rahmawati",
                DestinationAddress = "Jl. Kemang Raya No. 18, Jakarta Selatan",
                AssignedCourierId = "COURIER-01",
                Status = ShipmentStatus.InTransit,
                UpdatedAt = DateTimeOffset.UtcNow.AddMinutes(-10)
            };

            db.Shipments.AddRange(shipment1, shipment2);

            db.CourierLocations.Add(new CourierLocation
            {
                CourierId = "COURIER-01",
                ShipmentId = shipment2.Id,
                Latitude = -6.229728m,
                Longitude = 106.816900m,
                RecordedAt = DateTimeOffset.UtcNow.AddMinutes(-5)
            });
        }

        if (!await db.B2bInvoices.AnyAsync(ct))
        {
            var subTotal = 29000000m;
            var taxAmount = Math.Round(subTotal * TaxRates.PpnRate, 2, MidpointRounding.AwayFromZero);
            var grandTotal = subTotal + taxAmount;
            var refNo = "INV-B2B-2026-001";

            db.B2bInvoices.Add(new B2bInvoice
            {
                InvoiceNumber = refNo,
                ClientCompanyName = "PT Teknologi Nusantara Abadi",
                ExternalOrderRef = "PO-TNA-8821",
                SubTotal = subTotal,
                TaxAmount = taxAmount,
                GrandTotal = grandTotal,
                Status = InvoiceStatus.Issued,
                IssuedAt = DateTimeOffset.UtcNow.AddHours(-2)
            });

            db.JournalEntries.AddRange(
                new JournalEntry
                {
                    ReferenceNo = refNo,
                    AccountCode = AccountCodes.AccountsReceivable,
                    Debit = grandTotal,
                    Credit = 0m,
                    Description = "B2B Invoice Issued - PT Teknologi Nusantara Abadi",
                    RecordedAt = DateTimeOffset.UtcNow.AddHours(-2)
                },
                new JournalEntry
                {
                    ReferenceNo = refNo,
                    AccountCode = AccountCodes.SalesRevenue,
                    Debit = 0m,
                    Credit = subTotal,
                    Description = "B2B Sales Revenue - PT Teknologi Nusantara Abadi",
                    RecordedAt = DateTimeOffset.UtcNow.AddHours(-2)
                },
                new JournalEntry
                {
                    ReferenceNo = refNo,
                    AccountCode = AccountCodes.TaxPayable,
                    Debit = 0m,
                    Credit = taxAmount,
                    Description = "PPN 11% Output Tax - PT Teknologi Nusantara Abadi",
                    RecordedAt = DateTimeOffset.UtcNow.AddHours(-2)
                }
            );
        }

        await db.SaveChangesAsync(ct);
    }
}
