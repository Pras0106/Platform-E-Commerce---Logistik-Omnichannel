namespace WarehouseErp.Api.Domain.Exceptions;

public class InsufficientStockException : Exception
{
    public string Sku { get; }
    public int Requested { get; }
    public int Available { get; }

    public InsufficientStockException(string sku, int requested, int available)
        : base($"Insufficient stock for SKU '{sku}'. Requested: {requested}, Available: {available}.")
    {
        Sku = sku;
        Requested = requested;
        Available = available;
    }
}

public class ConcurrencyConflictException : Exception
{
    public ConcurrencyConflictException(string message) : base(message) { }
}

public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}

public class DomainValidationException : Exception
{
    public DomainValidationException(string message) : base(message) { }
}
