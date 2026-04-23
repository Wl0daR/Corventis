using FluentValidation;
using NexusWMS.Application.ReceivingOrders.Commands.CreateReceivingOrder;

namespace NexusWMS.Application.ReceivingOrders.Validators;

/// <summary>Validates <see cref="CreateReceivingOrderCommand"/> before it reaches the handler.</summary>
public sealed class CreateReceivingOrderCommandValidator : AbstractValidator<CreateReceivingOrderCommand>
{
    /// <summary>Initialises validation rules.</summary>
    public CreateReceivingOrderCommandValidator()
    {
        RuleFor(x => x.WarehouseId).NotEmpty();
        RuleFor(x => x.SupplierId).NotEmpty();
        RuleFor(x => x.ExpectedAt).GreaterThan(DateTime.UtcNow).WithMessage("ExpectedAt must be a future date.");
        RuleFor(x => x.Lines).NotEmpty().WithMessage("At least one order line is required.");
        RuleForEach(x => x.Lines).ChildRules(line =>
        {
            line.RuleFor(l => l.ProductId).NotEmpty();
            line.RuleFor(l => l.ExpectedQty).GreaterThan(0);
        });
    }
}
