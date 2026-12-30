namespace FleetStock.Api.Domain.Exceptions;

public sealed class InsufficientStockException : Exception
{
    public InsufficientStockException(string message) : base(message) { }

    public InsufficientStockException(int currentStock, int requestedQuantity)
        : base($"Insufficient stock. Current stock is {currentStock}, requested quantity is {requestedQuantity}.") { }
}
