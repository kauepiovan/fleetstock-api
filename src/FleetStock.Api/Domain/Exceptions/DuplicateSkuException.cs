namespace FleetStock.Api.Domain.Exceptions;

public sealed class DuplicateSkuException : Exception
{
    public string Sku { get; }

    public DuplicateSkuException(string sku)
        : base($"A product with SKU '{sku}' already exists.")
    {
        Sku = sku;
    }
}
