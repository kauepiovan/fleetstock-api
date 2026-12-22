using FleetStock.Api.Domain.Entities;
using FleetStock.Api.DTOs;
using FluentValidation;

namespace FleetStock.Api.Validators;

public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductRequestValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(c => c.Sku)
            .NotEmpty()
            .WithMessage("Sku is required")
            .Must(sku => !sku.Any(char.IsWhiteSpace))
            .WithMessage("Sku must not contain whitespaces")
            .MaximumLength(Product.SkuMaxLength)
            .WithMessage($"Sku must be at most {Product.SkuMaxLength} characters");

        RuleFor(c => c.Name)
            .NotEmpty().WithMessage("Name is required")
            .Must(name => name.Trim().Length <= Product.NameMaxLength)
            .WithMessage($"Name must be at most {Product.NameMaxLength} characters")
            .Must(name => name.Trim().Length >= Product.NameMinLength)
            .WithMessage($"Name must be at least {Product.NameMinLength} characters");

        RuleFor(c => c.Category)
            .NotEmpty()
            .WithMessage("Category is required")
            .Must(category => category.Trim().Length <= Product.CategoryMaxLength)
            .WithMessage($"Category must be at most {Product.CategoryMaxLength} characters");

        RuleFor(c => c.MinimumStock)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Minimum stock must be greater than or equal to 0");

        RuleFor(c => c.InitialStock)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Initial stock must be greater than or equal to 0");
    }
}