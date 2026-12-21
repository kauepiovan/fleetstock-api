using FleetStock.Api.Domain.Enums;

namespace FleetStock.Api.Domain.Entities;

public class StockMovement
{
    public const int ReasonMaxLength = 300;

    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public MovementType Type { get; private set; }
    public int Quantity { get; private set; }
    public string Reason { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }

    public Product Product { get; private set; } = null!;

    private StockMovement() { }

    public StockMovement(Guid productId, MovementType type, int quantity, string reason)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException("Product id must not be empty", nameof(productId));
        if (!Enum.IsDefined(type))
            throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown movement type");
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);

        reason = reason.Trim();

        if (reason.Length > ReasonMaxLength)
            throw new ArgumentException($"Reason must be at most {ReasonMaxLength} characters", nameof(reason));
        
        Id = Guid.NewGuid();
        ProductId = productId;
        Type = type;
        Quantity = quantity;
        Reason = reason;
        CreatedAt = DateTimeOffset.UtcNow;
    }
}

