using Microsoft.EntityFrameworkCore;
using WarehouseErp.Api.Domain.Entities;

namespace WarehouseErp.Api.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<B2bInvoice> B2bInvoices => Set<B2bInvoice>();
    public DbSet<JournalEntry> JournalEntries => Set<JournalEntry>();
    public DbSet<Shipment> Shipments => Set<Shipment>();
    public DbSet<CourierLocation> CourierLocations => Set<CourierLocation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Warehouse>(entity =>
        {
            entity.ToTable("Warehouses");
            entity.HasKey(w => w.Id);
            entity.HasIndex(w => w.Code).IsUnique();
            entity.Property(w => w.Code).HasMaxLength(20).IsRequired();
            entity.Property(w => w.Name).HasMaxLength(100).IsRequired();
            entity.Property(w => w.City).HasMaxLength(80).IsRequired();
        });

        modelBuilder.Entity<InventoryItem>(entity =>
        {
            entity.ToTable("InventoryItems");
            entity.HasKey(i => i.Id);
            entity.HasIndex(i => i.Sku).IsUnique();
            entity.Property(i => i.Sku).HasMaxLength(50).IsRequired();
            entity.Property(i => i.ProductName).HasMaxLength(150).IsRequired();
            entity.Property(i => i.UnitPrice).HasColumnType("decimal(18,2)");
            entity.Property(i => i.RowVersion).IsRowVersion();

            entity.HasOne(i => i.Warehouse)
                  .WithMany(w => w.InventoryItems)
                  .HasForeignKey(i => i.WarehouseId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<B2bInvoice>(entity =>
        {
            entity.ToTable("B2bInvoices");
            entity.HasKey(b => b.Id);
            entity.HasIndex(b => b.InvoiceNumber).IsUnique();
            entity.Property(b => b.InvoiceNumber).HasMaxLength(40).IsRequired();
            entity.Property(b => b.ClientCompanyName).HasMaxLength(150).IsRequired();
            entity.Property(b => b.ExternalOrderRef).HasMaxLength(50);
            entity.Property(b => b.SubTotal).HasColumnType("decimal(18,2)");
            entity.Property(b => b.TaxAmount).HasColumnType("decimal(18,2)");
            entity.Property(b => b.GrandTotal).HasColumnType("decimal(18,2)");
            entity.Property(b => b.Status).HasMaxLength(20).IsRequired();
        });

        modelBuilder.Entity<JournalEntry>(entity =>
        {
            entity.ToTable("JournalEntries");
            entity.HasKey(j => j.Id);
            entity.HasIndex(j => j.ReferenceNo);
            entity.Property(j => j.ReferenceNo).HasMaxLength(50).IsRequired();
            entity.Property(j => j.AccountCode).HasMaxLength(20).IsRequired();
            entity.Property(j => j.Debit).HasColumnType("decimal(18,2)");
            entity.Property(j => j.Credit).HasColumnType("decimal(18,2)");
            entity.Property(j => j.Description).HasMaxLength(255).IsRequired();
        });

        modelBuilder.Entity<Shipment>(entity =>
        {
            entity.ToTable("Shipments");
            entity.HasKey(s => s.Id);
            entity.HasIndex(s => s.TrackingNumber).IsUnique();
            entity.HasIndex(s => s.AssignedCourierId);
            entity.Property(s => s.TrackingNumber).HasMaxLength(40).IsRequired();
            entity.Property(s => s.OrderReference).HasMaxLength(40).IsRequired();
            entity.Property(s => s.RecipientName).HasMaxLength(100).IsRequired();
            entity.Property(s => s.DestinationAddress).HasMaxLength(255).IsRequired();
            entity.Property(s => s.AssignedCourierId).HasMaxLength(50).IsRequired();
            entity.Property(s => s.Status).HasMaxLength(30).IsRequired();
        });

        modelBuilder.Entity<CourierLocation>(entity =>
        {
            entity.ToTable("CourierLocations");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Id).UseIdentityColumn();
            entity.Property(c => c.CourierId).HasMaxLength(50).IsRequired();
            entity.Property(c => c.Latitude).HasColumnType("decimal(9,6)");
            entity.Property(c => c.Longitude).HasColumnType("decimal(9,6)");

            entity.HasOne(c => c.Shipment)
                  .WithMany(s => s.Locations)
                  .HasForeignKey(c => c.ShipmentId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
