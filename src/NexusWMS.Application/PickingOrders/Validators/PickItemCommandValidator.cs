using FluentValidation;
using NexusWMS.Application.PickingOrders.Commands.PickItem;

namespace NexusWMS.Application.PickingOrders.Validators;

/// <summary>Validates <see cref="PickItemCommand"/> before it reaches the handler.</summary>
public sealed class PickItemCommandValidator : AbstractValidator<PickItemCommand>
{
    /// <summary>Initialises validation rules.</summary>
    public PickItemCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty();
        RuleFor(x => x.LineId).NotEmpty();
        RuleFor(x => x.LocationId).NotEmpty();
        RuleFor(x => x.PickedQty).GreaterThan(0).WithMessage("PickedQty must be greater than zero.");
    }
}
