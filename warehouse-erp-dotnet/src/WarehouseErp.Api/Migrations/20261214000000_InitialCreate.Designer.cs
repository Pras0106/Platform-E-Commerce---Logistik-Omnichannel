using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using WarehouseErp.Api.Infrastructure.Data;

#nullable disable

namespace WarehouseErp.Api.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20261214000000_InitialCreate")]
    partial class InitialCreate
    {
        /// <inheritdoc />
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "8.0.11")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("WarehouseErp.Api.Domain.Entities.B2bInvoice", b =>
                {
                    b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
                    b.Property<string>("ClientCompanyName").IsRequired().HasMaxLength(150).HasColumnType("nvarchar(150)");
                    b.Property<string>("ExternalOrderRef").HasMaxLength(50).HasColumnType("nvarchar(50)");
                    b.Property<decimal>("GrandTotal").HasColumnType("decimal(18,2)");
                    b.Property<string>("InvoiceNumber").IsRequired().HasMaxLength(40).HasColumnType("nvarchar(40)");
                    b.Property<DateTimeOffset>("IssuedAt").HasColumnType("datetimeoffset");
                    b.Property<string>("Status").IsRequired().HasMaxLength(20).HasColumnType("nvarchar(20)");
                    b.Property<decimal>("SubTotal").HasColumnType("decimal(18,2)");
                    b.Property<decimal>("TaxAmount").HasColumnType("decimal(18,2)");
                    b.HasKey("Id");
                    b.HasIndex("InvoiceNumber").IsUnique();
                    b.ToTable("B2bInvoices", (string)null);
                });

            modelBuilder.Entity("WarehouseErp.Api.Domain.Entities.CourierLocation", b =>
                {
                    b.Property<long>("Id").ValueGeneratedOnAdd().HasColumnType("bigint");
                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<long>("Id"));
                    b.Property<string>("CourierId").IsRequired().HasMaxLength(50).HasColumnType("nvarchar(50)");
                    b.Property<decimal>("Latitude").HasColumnType("decimal(9,6)");
                    b.Property<decimal>("Longitude").HasColumnType("decimal(9,6)");
                    b.Property<DateTimeOffset>("RecordedAt").HasColumnType("datetimeoffset");
                    b.Property<Guid>("ShipmentId").HasColumnType("uniqueidentifier");
                    b.HasKey("Id");
                    b.HasIndex("ShipmentId");
                    b.ToTable("CourierLocations", (string)null);
                });

            modelBuilder.Entity("WarehouseErp.Api.Domain.Entities.InventoryItem", b =>
                {
                    b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
                    b.Property<string>("ProductName").IsRequired().HasMaxLength(150).HasColumnType("nvarchar(150)");
                    b.Property<int>("QuantityOnHand").HasColumnType("int");
                    b.Property<int>("QuantityReserved").HasColumnType("int");
                    b.Property<byte[]>("RowVersion").IsConcurrencyToken().IsRequired().ValueGeneratedOnAddOrUpdate().HasColumnType("rowversion");
                    b.Property<string>("Sku").IsRequired().HasMaxLength(50).HasColumnType("nvarchar(50)");
                    b.Property<decimal>("UnitPrice").HasColumnType("decimal(18,2)");
                    b.Property<Guid>("WarehouseId").HasColumnType("uniqueidentifier");
                    b.HasKey("Id");
                    b.HasIndex("Sku").IsUnique();
                    b.HasIndex("WarehouseId");
                    b.ToTable("InventoryItems", (string)null);
                });

            modelBuilder.Entity("WarehouseErp.Api.Domain.Entities.JournalEntry", b =>
                {
                    b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
                    b.Property<string>("AccountCode").IsRequired().HasMaxLength(20).HasColumnType("nvarchar(20)");
                    b.Property<decimal>("Credit").HasColumnType("decimal(18,2)");
                    b.Property<decimal>("Debit").HasColumnType("decimal(18,2)");
                    b.Property<string>("Description").IsRequired().HasMaxLength(255).HasColumnType("nvarchar(255)");
                    b.Property<DateTimeOffset>("RecordedAt").HasColumnType("datetimeoffset");
                    b.Property<string>("ReferenceNo").IsRequired().HasMaxLength(50).HasColumnType("nvarchar(50)");
                    b.HasKey("Id");
                    b.HasIndex("ReferenceNo");
                    b.ToTable("JournalEntries", (string)null);
                });

            modelBuilder.Entity("WarehouseErp.Api.Domain.Entities.Shipment", b =>
                {
                    b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
                    b.Property<string>("AssignedCourierId").IsRequired().HasMaxLength(50).HasColumnType("nvarchar(50)");
                    b.Property<string>("DestinationAddress").IsRequired().HasMaxLength(255).HasColumnType("nvarchar(255)");
                    b.Property<string>("OrderReference").IsRequired().HasMaxLength(40).HasColumnType("nvarchar(40)");
                    b.Property<string>("RecipientName").IsRequired().HasMaxLength(100).HasColumnType("nvarchar(100)");
                    b.Property<string>("Status").IsRequired().HasMaxLength(30).HasColumnType("nvarchar(30)");
                    b.Property<string>("TrackingNumber").IsRequired().HasMaxLength(40).HasColumnType("nvarchar(40)");
                    b.Property<DateTimeOffset>("UpdatedAt").HasColumnType("datetimeoffset");
                    b.HasKey("Id");
                    b.HasIndex("AssignedCourierId");
                    b.HasIndex("TrackingNumber").IsUnique();
                    b.ToTable("Shipments", (string)null);
                });

            modelBuilder.Entity("WarehouseErp.Api.Domain.Entities.Warehouse", b =>
                {
                    b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
                    b.Property<string>("City").IsRequired().HasMaxLength(80).HasColumnType("nvarchar(80)");
                    b.Property<string>("Code").IsRequired().HasMaxLength(20).HasColumnType("nvarchar(20)");
                    b.Property<string>("Name").IsRequired().HasMaxLength(100).HasColumnType("nvarchar(100)");
                    b.HasKey("Id");
                    b.HasIndex("Code").IsUnique();
                    b.ToTable("Warehouses", (string)null);
                });

            modelBuilder.Entity("WarehouseErp.Api.Domain.Entities.CourierLocation", b =>
                {
                    b.HasOne("WarehouseErp.Api.Domain.Entities.Shipment", "Shipment")
                        .WithMany("Locations")
                        .HasForeignKey("ShipmentId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();
                    b.Navigation("Shipment");
                });

            modelBuilder.Entity("WarehouseErp.Api.Domain.Entities.InventoryItem", b =>
                {
                    b.HasOne("WarehouseErp.Api.Domain.Entities.Warehouse", "Warehouse")
                        .WithMany("InventoryItems")
                        .HasForeignKey("WarehouseId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();
                    b.Navigation("Warehouse");
                });

            modelBuilder.Entity("WarehouseErp.Api.Domain.Entities.Shipment", b =>
                {
                    b.Navigation("Locations");
                });

            modelBuilder.Entity("WarehouseErp.Api.Domain.Entities.Warehouse", b =>
                {
                    b.Navigation("InventoryItems");
                });
#pragma warning restore 612, 618
        }
    }
}
