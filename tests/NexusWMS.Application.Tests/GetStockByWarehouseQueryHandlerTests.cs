using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NexusWMS.Application.Stock.Queries.GetStockByWarehouse;
using NexusWMS.Domain.Entities;
using NexusWMS.Domain.Repositories;
using NexusWMS.Domain.ValueObjects;

namespace NexusWMS.Application.Tests;

public class GetStockByWarehouseQueryHandlerTests
{
    private readonly Mock<IWarehouseRepository> _warehouseRepo = new();
    private readonly Mock<IStockItemRepository> _stockRepo = new();
    private readonly GetStockByWarehouseQueryHandler _handler;

    public GetStockByWarehouseQueryHandlerTests()
    {
        _handler = new GetStockByWarehouseQueryHandler(
            _warehouseRepo.Object, _stockRepo.Object,
            NullLogger<GetStockByWarehouseQueryHandler>.Instance);
    }

    private static Warehouse BuildWarehouse(Guid warehouseId, Guid locationId)
    {
        var warehouse = new Warehouse(warehouseId, "WH-1",
            new Address("Street", "City", "00-000", "PL"), 1000m);
        warehouse.AddLocation(new Location(locationId, warehouseId, "A", 1, 1, 500m));
        return warehouse;
    }

    [Fact]
    public async Task Handle_ShouldReturnStockItems()
    {
        var warehouseId = Guid.NewGuid();
        var locationId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var warehouse = BuildWarehouse(warehouseId, locationId);
        var stockItem = new StockItem(Guid.NewGuid(), productId, locationId, new Quantity(15));

        _warehouseRepo.Setup(r => r.GetByIdAsync(warehouseId, It.IsAny<CancellationToken>()))
                      .ReturnsAsync(warehouse);
        _stockRepo.Setup(r => r.GetByLocationIdAsync(locationId, It.IsAny<CancellationToken>()))
                  .ReturnsAsync((IReadOnlyList<StockItem>)[stockItem]);

        var result = await _handler.Handle(new GetStockByWarehouseQuery(warehouseId), CancellationToken.None);

        result.Should().HaveCount(1);
        result[0].ProductId.Should().Be(productId);
        result[0].Quantity.Should().Be(15);
    }

    [Fact]
    public async Task Handle_ShouldReturnEmpty_WhenNoStock()
    {
        var warehouseId = Guid.NewGuid();
        var locationId = Guid.NewGuid();
        var warehouse = BuildWarehouse(warehouseId, locationId);

        _warehouseRepo.Setup(r => r.GetByIdAsync(warehouseId, It.IsAny<CancellationToken>()))
                      .ReturnsAsync(warehouse);
        _stockRepo.Setup(r => r.GetByLocationIdAsync(locationId, It.IsAny<CancellationToken>()))
                  .ReturnsAsync((IReadOnlyList<StockItem>)[]);

        var result = await _handler.Handle(new GetStockByWarehouseQuery(warehouseId), CancellationToken.None);

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenWarehouseNotFound()
    {
        _warehouseRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                      .ReturnsAsync((Warehouse?)null);

        var act = async () => await _handler.Handle(
            new GetStockByWarehouseQuery(Guid.NewGuid()), CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}
