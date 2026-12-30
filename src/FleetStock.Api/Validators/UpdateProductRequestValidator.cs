using FleetStock.Api.Domain.Entities;
using FleetStock.Api.DTOs;
using FluentValidation;

namespace FleetStock.Api.Validators;

public class UpdateProductRequestValidator : AbstractValidator<UpdateProductRequest>
{
    public UpdateProductRequestValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;
        
        RuleFor(u => u.Sku)
            .NotEmpty()
            .WithMessage("Sku is required")
            .Must(sku => !sku.Any(char.IsWhiteSpace))
            .WithMessage("Sku must not contain whitespaces")
            .MaximumLength(Product.SkuMaxLength)
            .WithMessage($"Sku must be at most {Product.SkuMaxLength} characters");
        
        RuleFor(u => u.Name)
            .NotEmpty().WithMessage("Name is required")
            .Must(name => name.Trim().Length <= Product.NameMaxLength)
            .WithMessage($"Name must be at most {Product.NameMaxLength} characters")
            .Must(name => name.Trim().Length >= Product.NameMinLength)
            .WithMessage($"Name must be at least {Product.NameMinLength} characters");

        RuleFor(u => u.Category)
            .NotEmpty()
            .WithMessage("Category is required")
            .Must(category => category.Trim().Length <= Product.CategoryMaxLength)
            .WithMessage($"Category must be at most {Product.CategoryMaxLength} characters");

        RuleFor(u => u.MinimumStock)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Minimum stock must be greater than or equal to 0");
    }
}