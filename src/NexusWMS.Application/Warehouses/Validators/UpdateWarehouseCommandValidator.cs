using FluentValidation;
using NexusWMS.Application.Warehouses.Commands.UpdateWarehouse;

namespace NexusWMS.Application.Warehouses.Validators;

/// <summary>Validates <see cref="UpdateWarehouseCommand"/> before it reaches the handler.</summary>
public sealed class UpdateWarehouseCommandValidator : AbstractValidator<UpdateWarehouseCommand>
{
    /// <summary>Initialises validation rules.</summary>
    public UpdateWarehouseCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Street).NotEmpty().MaximumLength(300);
        RuleFor(x => x.City).NotEmpty().MaximumLength(100);
        RuleFor(x => x.PostalCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Country).NotEmpty().MaximumLength(100);
    }
}
