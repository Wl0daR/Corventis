using FluentValidation;
using NexusWMS.Application.PickingOrders.Commands.CompletePickingOrder;

namespace NexusWMS.Application.PickingOrders.Validators;

/// <summary>Validates <see cref="CompletePickingOrderCommand"/> before it reaches the handler.</summary>
public sealed class CompletePickingOrderCommandValidator : AbstractValidator<CompletePickingOrderCommand>
{
    /// <summary>Initialises validation rules.</summary>
    public CompletePickingOrderCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty();
    }
}
