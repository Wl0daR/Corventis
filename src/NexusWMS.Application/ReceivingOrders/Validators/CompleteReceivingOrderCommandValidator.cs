using FluentValidation;
using NexusWMS.Application.ReceivingOrders.Commands.CompleteReceivingOrder;

namespace NexusWMS.Application.ReceivingOrders.Validators;

/// <summary>Validates <see cref="CompleteReceivingOrderCommand"/> before it reaches the handler.</summary>
public sealed class CompleteReceivingOrderCommandValidator : AbstractValidator<CompleteReceivingOrderCommand>
{
    /// <summary>Initialises validation rules.</summary>
    public CompleteReceivingOrderCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty();
    }
}
