using FluentValidation;
using NexusWMS.Application.PickingOrders.Commands.CreatePickingOrder;

namespace NexusWMS.Application.PickingOrders.Validators;

/// <summary>Validates <see cref="CreatePickingOrderCommand"/> before it reaches the handler.</summary>
public sealed class CreatePickingOrderCommandValidator : AbstractValidator<CreatePickingOrderCommand>
{
    /// <summary>Initialises validation rules.</summary>
    public CreatePickingOrderCommandValidator()
    {
        RuleFor(x => x.WarehouseId).NotEmpty();
        RuleFor(x => x.ReferenceNumber).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Lines).NotEmpty().WithMessage("At least one picking line is required.");
        RuleForEach(x => x.Lines).ChildRules(line =>
        {
            line.RuleFor(l => l.ProductId).NotEmpty();
            line.RuleFor(l => l.LocationId).NotEmpty();
            line.RuleFor(l => l.RequestedQty).GreaterThan(0);
        });
    }
}
