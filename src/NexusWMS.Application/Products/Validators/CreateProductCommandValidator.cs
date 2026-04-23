using FluentValidation;
using NexusWMS.Application.Products.Commands.CreateProduct;

namespace NexusWMS.Application.Products.Validators;

/// <summary>Validates <see cref="CreateProductCommand"/> before it reaches the handler.</summary>
public sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    /// <summary>Initialises validation rules.</summary>
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.SKU)
            .NotEmpty()
            .Matches(@"^[A-Z0-9]{3,20}(-[A-Z0-9]{1,10})*$")
            .WithMessage("SKU must be 3–20 uppercase alphanumeric characters with optional hyphens.");

        RuleFor(x => x.Name).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Description).MaximumLength(1000).When(x => x.Description is not null);
        RuleFor(x => x.Barcode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Weight).GreaterThan(0).WithMessage("Weight must be greater than zero.");
        RuleFor(x => x.Category).NotEmpty().MaximumLength(100);
    }
}
