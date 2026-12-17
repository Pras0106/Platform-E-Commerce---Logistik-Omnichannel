using System.ComponentModel.DataAnnotations;

namespace WarehouseErp.Api.Application.DTOs;

// --- Inventory ---
public record InventoryItemDto(
    Guid Id,
    string WarehouseCode,
    string WarehouseName,
    string Sku,
    string ProductName,
    decimal UnitPrice,
    int QuantityOnHand,
    int QuantityReserved,
    int AvailableQuantity
);

public record SyncSkuRequest(
    [Required, MaxLength(50)] string Sku,
    [Required, MaxLength(150)] string ProductName,
    [Range(0, double.MaxValue)] decimal UnitPrice,
    int? InitialQuantity,
    string? WarehouseCode
);

public record AllocateItemRequest(
    [Required, MaxLength(50)] string Sku,
    [Range(1, int.MaxValue)] int Quantity
);

public record AllocateInventoryRequest(
    [Required, MaxLength(40)] string OrderReference,
    [Required, MaxLength(100)] string RecipientName,
    [Required, MaxLength(255)] string DestinationAddress,
    string? AssignedCourierId,
    [Required, MinLength(1)] List<AllocateItemRequest> Items
);

public record AllocateInventoryResponse(
    string OrderReference,
    string TrackingNumber,
    string ShipmentStatus,
    string AssignedCourierId,
    List<AllocatedLineResult> Items
);

public record AllocatedLineResult(string Sku, int AllocatedQuantity, int RemainingAvailable);

// --- POS Checkout ---
public record PosCheckoutItemRequest(
    [Required, MaxLength(50)] string Sku,
    [Range(1, int.MaxValue)] int Quantity
);

public record PosCheckoutRequest(
    string? CashierName,
    [Range(0, double.MaxValue)] decimal CashTendered,
    [Required, MinLength(1)] List<PosCheckoutItemRequest> Items
);

public record PosCheckoutLineDto(
    string Sku,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal
);

public record PosCheckoutResponse(
    string ReceiptNumber,
    decimal SubTotal,
    decimal TaxAmount,
    decimal GrandTotal,
    decimal CashTendered,
    decimal ChangeAmount,
    DateTimeOffset RecordedAt,
    List<PosCheckoutLineDto> Lines,
    List<JournalEntryDto> JournalEntries
);

// --- B2B Invoicing & Accounting ---
public record CreateB2bInvoiceRequest(
    [Required, MaxLength(150)] string ClientCompanyName,
    [MaxLength(50)] string? ExternalOrderRef,
    [Range(0.01, double.MaxValue)] decimal SubTotal,
    string? Status
);

public record B2bInvoiceDto(
    Guid Id,
    string InvoiceNumber,
    string ClientCompanyName,
    string? ExternalOrderRef,
    decimal SubTotal,
    decimal TaxAmount,
    decimal GrandTotal,
    string Status,
    DateTimeOffset IssuedAt
);

public record JournalEntryDto(
    Guid Id,
    string ReferenceNo,
    string AccountCode,
    decimal Debit,
    decimal Credit,
    string Description,
    DateTimeOffset RecordedAt
);

// --- Shipments & Telemetry ---
public record ShipmentDto(
    Guid Id,
    string TrackingNumber,
    string OrderReference,
    string RecipientName,
    string DestinationAddress,
    string AssignedCourierId,
    string Status,
    DateTimeOffset UpdatedAt,
    CourierLocationDto? LatestLocation
);

public record UpdateShipmentStatusRequest(
    [Required, MaxLength(30)] string Status
);

public record TelemetryRequest(
    [Required, MaxLength(50)] string CourierId,
    [Range(-90, 90)] decimal Latitude,
    [Range(-180, 180)] decimal Longitude
);

public record CourierLocationDto(
    long Id,
    string CourierId,
    Guid ShipmentId,
    decimal Latitude,
    decimal Longitude,
    DateTimeOffset RecordedAt
);
