using FluentValidation;
using NexusWMS.Application.Warehouses.Commands.DeactivateWarehouse;

namespace NexusWMS.Application.Warehouses.Validators;

/// <summary>Validates <see cref="DeactivateWarehouseCommand"/> before it reaches the handler.</summary>
public sealed class DeactivateWarehouseCommandValidator : AbstractValidator<DeactivateWarehouseCommand>
{
    /// <summary>Initialises validation rules.</summary>
    public DeactivateWarehouseCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
