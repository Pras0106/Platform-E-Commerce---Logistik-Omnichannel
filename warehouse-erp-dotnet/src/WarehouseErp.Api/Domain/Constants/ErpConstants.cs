namespace WarehouseErp.Api.Domain.Constants;

public static class InvoiceStatus
{
    public const string Draft = "DRAFT";
    public const string Issued = "ISSUED";
    public const string Paid = "PAID";
    public const string Overdue = "OVERDUE";

    public static readonly string[] All = [Draft, Issued, Paid, Overdue];
}

public static class ShipmentStatus
{
    public const string ReadyForPickup = "READY_FOR_PICKUP";
    public const string InTransit = "IN_TRANSIT";
    public const string Delivered = "DELIVERED";
    public const string Failed = "FAILED";

    public static readonly string[] All = [ReadyForPickup, InTransit, Delivered, Failed];
}

public static class AccountCodes
{
    public const string Cash = "1100-CASH";
    public const string AccountsReceivable = "1200-AR";
    public const string SalesRevenue = "4100-SALES";
    public const string TaxPayable = "2100-TAX-PAYABLE";
}

public static class TaxRates
{
    public const decimal PpnRate = 0.11m;
}
