using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NexusWMS.Application.ReceivingOrders.Commands.ReceiveItem;
using NexusWMS.Domain.Entities;
using NexusWMS.Domain.Enums;
using NexusWMS.Domain.Repositories;
using NexusWMS.Domain.ValueObjects;

namespace NexusWMS.Application.Tests;

public class ReceiveItemCommandHandlerTests
{
    private readonly Mock<IReceivingOrderRepository> _repo = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly ReceiveItemCommandHandler _handler;

    public ReceiveItemCommandHandlerTests()
    {
        _handler = new ReceiveItemCommandHandler(
            _repo.Object, _uow.Object,
            NullLogger<ReceiveItemCommandHandler>.Instance);
    }

    private static (ReceivingOrder order, ReceivingOrderLine line) BuildPendingOrder()
    {
        var orderId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var order = new ReceivingOrder(orderId, Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow.AddDays(1));
        var line = new ReceivingOrderLine(Guid.NewGuid(), orderId, productId, new Quantity(10));
        order.AddLine(line);
        return (order, line);
    }

    [Fact]
    public async Task Handle_ShouldUpdateReceivedQty()
    {
        var (order, line) = BuildPendingOrder();
        _repo.Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>()))
             .ReturnsAsync(order);

        await _handler.Handle(new ReceiveItemCommand(order.Id, line.ProductId, 6), CancellationToken.None);

        line.ReceivedQty.Value.Should().Be(6);
    }

    [Fact]
    public async Task Handle_ShouldAutoStartOrder_WhenPending()
    {
        var (order, line) = BuildPendingOrder();
        _repo.Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>()))
             .ReturnsAsync(order);

        await _handler.Handle(new ReceiveItemCommand(order.Id, line.ProductId, 1), CancellationToken.None);

        order.Status.Should().Be(ReceivingOrderStatus.InProgress);
    }

    [Fact]
    public async Task Handle_ShouldSaveChanges()
    {
        var (order, line) = BuildPendingOrder();
        _repo.Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>()))
             .ReturnsAsync(order);

        await _handler.Handle(new ReceiveItemCommand(order.Id, line.ProductId, 3), CancellationToken.None);

        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenOrderNotFound()
    {
        _repo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
             .ReturnsAsync((ReceivingOrder?)null);

        var act = async () => await _handler.Handle(
            new ReceiveItemCommand(Guid.NewGuid(), Guid.NewGuid(), 1), CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenProductNotInOrder()
    {
        var (order, _) = BuildPendingOrder();
        _repo.Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>()))
             .ReturnsAsync(order);

        var act = async () => await _handler.Handle(
            new ReceiveItemCommand(order.Id, Guid.NewGuid(), 1), CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}
