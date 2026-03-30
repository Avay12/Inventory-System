using FluentValidation;

namespace InventorySystem.Application.Features.Products.Commands;

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(p => p.Name)
            .NotEmpty().WithMessage("Product name is required.")
            .MaximumLength(100).WithMessage("Name must not exceed 100 characters.");

        RuleFor(p => p.Price)
            .GreaterThan(0).WithMessage("Price must be greater than zero.");

        RuleFor(p => p.CategoryId)
            .NotEmpty().WithMessage("Category is required.");
            
        RuleFor(p => p.UnitOfMeasure)
            .IsInEnum().WithMessage("Invalid unit of measure.");
    }
}
