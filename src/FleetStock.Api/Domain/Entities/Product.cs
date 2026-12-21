namespace FleetStock.Api.Domain.Entities;

public class Product
{
    public const int SkuMaxLength = 50;
    public const int NameMaxLength = 150;
    public const int NameMinLength = 3;
    public const int CategoryMaxLength = 80;

    public Guid Id { get; private set; }
    public string Sku { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string Category { get; private set; } = string.Empty;
    public int MinimumStock { get; private set; }
    public int CurrentStock { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private readonly List<StockMovement> _stockMovements = [];
    public IReadOnlyCollection<StockMovement> StockMovements => _stockMovements.AsReadOnly();

    private Product() { }

    public Product(string sku, string name, string category, int minimumStock, int initialStock)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(initialStock);

        var now = DateTimeOffset.UtcNow;

        Id = Guid.NewGuid();
        CurrentStock = initialStock;
        IsActive = true;
        CreatedAt = now;
        SetProductDetails(sku, name, category, minimumStock, now);
    }

    public void UpdateProduct(string sku, string name, string category, int minimumStock)
    {
        SetProductDetails(sku, name, category, minimumStock, DateTimeOffset.UtcNow);
    }

    public void Deactivate()
    {
        if (IsActive)
        {
            IsActive = false;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }

    private void SetProductDetails(string sku, string name, string category, int minimumStock, DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sku);
        if (sku.Any(char.IsWhiteSpace))
            throw new ArgumentException("Sku must not contain whitespaces", nameof(sku));
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(category);
        ArgumentOutOfRangeException.ThrowIfNegative(minimumStock);

        sku = sku.ToUpperInvariant();
        name = name.Trim();
        category = category.Trim();

        if (sku.Length > SkuMaxLength)
            throw new ArgumentException($"Sku must be at most {SkuMaxLength} characters", nameof(sku));
        if (name.Length > NameMaxLength)
            throw new ArgumentException($"Name must be at most {NameMaxLength} characters", nameof(name));
        if (name.Length < NameMinLength)
            throw new ArgumentException($"Name must be at least {NameMinLength} characters", nameof(name));
        if (category.Length > CategoryMaxLength)
            throw new ArgumentException($"Category must be at most {CategoryMaxLength} characters", nameof(category));

        Sku = sku;
        Name = name;
        Category = category;
        MinimumStock = minimumStock;
        UpdatedAt = now;
    }
}

