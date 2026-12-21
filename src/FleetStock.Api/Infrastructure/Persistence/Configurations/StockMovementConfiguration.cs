using FleetStock.Api.Domain.Entities;
using FleetStock.Api.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FleetStock.Api.Infrastructure.Persistence.Configurations;

public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.ToTable("stock_movements", t =>
        {
            t.HasCheckConstraint("CK_stock_movements_Quantity", "\"Quantity\" > 0");
            t.HasCheckConstraint(
                "CK_stock_movements_Type",
                $"\"Type\" IN ('{nameof(MovementType.In)}', '{nameof(MovementType.Out)}')");
        });

        builder.HasKey(s => s.Id);

        builder.Property(s => s.ProductId)
            .IsRequired();

        builder.Property(s => s.Type)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(10);

        builder.Property(s => s.Quantity)
            .IsRequired();

        builder.Property(s => s.Reason)
            .IsRequired()
            .HasMaxLength(StockMovement.ReasonMaxLength);

        builder.Property(s => s.CreatedAt)
            .IsRequired();

        builder.HasIndex(s => new { s.ProductId, s.CreatedAt })
            .IsDescending(false, true);

        builder.HasIndex(s => s.CreatedAt)
            .IsDescending();
    }
}

