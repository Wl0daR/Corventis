using FluentValidation;
using NexusWMS.Application.Products.Commands.UpdateProduct;

namespace NexusWMS.Application.Products.Validators;

/// <summary>Validates <see cref="UpdateProductCommand"/> before it reaches the handler.</summary>
public sealed class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    /// <summary>Initialises validation rules.</summary>
    public UpdateProductCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Description).MaximumLength(1000).When(x => x.Description is not null);
        RuleFor(x => x.Weight).GreaterThan(0);
        RuleFor(x => x.Category).NotEmpty().MaximumLength(100);
    }
}
