using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NexusWMS.Application.PickingOrders.Commands.PickItem;
using NexusWMS.Domain.Entities;
using NexusWMS.Domain.Enums;
using NexusWMS.Domain.Repositories;
using NexusWMS.Domain.ValueObjects;

namespace NexusWMS.Application.Tests;

public class PickItemCommandHandlerTests
{
    private readonly Mock<IPickingOrderRepository> _orderRepo = new();
    private readonly Mock<IStockItemRepository> _stockRepo = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly PickItemCommandHandler _handler;

    public PickItemCommandHandlerTests()
    {
        _handler = new PickItemCommandHandler(
            _orderRepo.Object, _stockRepo.Object, _uow.Object,
            NullLogger<PickItemCommandHandler>.Instance);
    }

    private (PickingOrder order, PickingOrderLine line, StockItem stock, Guid locationId) BuildScenario()
    {
        var locationId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var order = new PickingOrder(orderId, Guid.NewGuid(), "REF-TEST");
        var line = new PickingOrderLine(Guid.NewGuid(), orderId, productId, new Quantity(5), locationId);
        order.AddLine(line);
        var stock = new StockItem(Guid.NewGuid(), productId, locationId, new Quantity(10));
        stock.Reserve(5);
        return (order, line, stock, locationId);
    }

    [Fact]
    public async Task Handle_ShouldPickLine()
    {
        var (order, line, stock, locationId) = BuildScenario();
        _orderRepo.Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>())).ReturnsAsync(order);
        _stockRepo.Setup(r => r.GetByProductAndLocationAsync(line.ProductId, locationId, It.IsAny<CancellationToken>()))
                  .ReturnsAsync(stock);

        await _handler.Handle(new PickItemCommand(order.Id, line.Id, 5, locationId), CancellationToken.None);

        line.PickedQty.Value.Should().Be(5);
        line.IsComplete.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_ShouldAutoStartOrder_WhenPending()
    {
        var (order, line, stock, locationId) = BuildScenario();
        _orderRepo.Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>())).ReturnsAsync(order);
        _stockRepo.Setup(r => r.GetByProductAndLocationAsync(line.ProductId, locationId, It.IsAny<CancellationToken>()))
                  .ReturnsAsync(stock);

        await _handler.Handle(new PickItemCommand(order.Id, line.Id, 5, locationId), CancellationToken.None);

        order.Status.Should().Be(PickingOrderStatus.InProgress);
    }

    [Fact]
    public async Task Handle_ShouldDeductStock()
    {
        var (order, line, stock, locationId) = BuildScenario();
        _orderRepo.Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>())).ReturnsAsync(order);
        _stockRepo.Setup(r => r.GetByProductAndLocationAsync(line.ProductId, locationId, It.IsAny<CancellationToken>()))
                  .ReturnsAsync(stock);

        await _handler.Handle(new PickItemCommand(order.Id, line.Id, 5, locationId), CancellationToken.None);

        stock.Quantity.Value.Should().Be(5);
        stock.ReservedQuantity.Value.Should().Be(0);
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenOrderNotFound()
    {
        _orderRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                  .ReturnsAsync((PickingOrder?)null);

        var act = async () => await _handler.Handle(
            new PickItemCommand(Guid.NewGuid(), Guid.NewGuid(), 1, Guid.NewGuid()), CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task Handle_ShouldSaveChanges()
    {
        var (order, line, stock, locationId) = BuildScenario();
        _orderRepo.Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>())).ReturnsAsync(order);
        _stockRepo.Setup(r => r.GetByProductAndLocationAsync(line.ProductId, locationId, It.IsAny<CancellationToken>()))
                  .ReturnsAsync(stock);

        await _handler.Handle(new PickItemCommand(order.Id, line.Id, 5, locationId), CancellationToken.None);

        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
