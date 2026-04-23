using FluentValidation;
using NexusWMS.Application.ReceivingOrders.Commands.ReceiveItem;

namespace NexusWMS.Application.ReceivingOrders.Validators;

/// <summary>Validates <see cref="ReceiveItemCommand"/> before it reaches the handler.</summary>
public sealed class ReceiveItemCommandValidator : AbstractValidator<ReceiveItemCommand>
{
    /// <summary>Initialises validation rules.</summary>
    public ReceiveItemCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty();
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.ReceivedQty).GreaterThan(0).WithMessage("ReceivedQty must be greater than zero.");
    }
}
