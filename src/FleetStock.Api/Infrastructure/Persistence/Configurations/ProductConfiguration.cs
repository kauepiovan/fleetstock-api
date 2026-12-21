using FleetStock.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FleetStock.Api.Infrastructure.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products", t =>
        {
            t.HasCheckConstraint("CK_products_Name", $"char_length(\"Name\") >= {Product.NameMinLength}");
            t.HasCheckConstraint("CK_products_MinimumStock", "\"MinimumStock\" >= 0");
            t.HasCheckConstraint("CK_products_CurrentStock", "\"CurrentStock\" >= 0");
        });

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Sku)
            .IsRequired()
            .HasMaxLength(Product.SkuMaxLength);

        builder.HasIndex(p => p.Sku)
            .IsUnique();

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(Product.NameMaxLength);

        builder.Property(p => p.Category)
            .IsRequired()
            .HasMaxLength(Product.CategoryMaxLength);

        builder.Property(p => p.MinimumStock)
            .IsRequired();

        builder.Property(p => p.CurrentStock)
            .IsRequired();

        builder.Property(p => p.IsActive)
            .IsRequired();

        builder.Property(p => p.CreatedAt)
            .IsRequired();

        builder.Property(p => p.UpdatedAt)
            .IsRequired();

        builder.HasMany(p => p.StockMovements)
            .WithOne(s => s.Product)
            .HasForeignKey(s => s.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

