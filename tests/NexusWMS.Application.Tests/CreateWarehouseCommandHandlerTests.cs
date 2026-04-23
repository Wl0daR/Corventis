using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NexusWMS.Application.Warehouses.Commands.CreateWarehouse;
using NexusWMS.Domain.Entities;
using NexusWMS.Domain.Repositories;

namespace NexusWMS.Application.Tests;

public class CreateWarehouseCommandHandlerTests
{
    private readonly Mock<IWarehouseRepository> _repo = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly CreateWarehouseCommandHandler _handler;

    public CreateWarehouseCommandHandlerTests()
    {
        _handler = new CreateWarehouseCommandHandler(
            _repo.Object, _uow.Object,
            NullLogger<CreateWarehouseCommandHandler>.Instance);
    }

    [Fact]
    public async Task Handle_ShouldReturnNewGuid()
    {
        var command = new CreateWarehouseCommand("WH-1", "ul. Testowa 1", "Warszawa", "00-001", "PL", 1000m);

        var id = await _handler.Handle(command, CancellationToken.None);

        id.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public async Task Handle_ShouldCallAddAsync()
    {
        var command = new CreateWarehouseCommand("WH-1", "ul. Testowa 1", "Warszawa", "00-001", "PL", 1000m);

        await _handler.Handle(command, CancellationToken.None);

        _repo.Verify(r => r.AddAsync(It.IsAny<Warehouse>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldSaveChanges()
    {
        var command = new CreateWarehouseCommand("WH-1", "ul. Testowa 1", "Warszawa", "00-001", "PL", 1000m);

        await _handler.Handle(command, CancellationToken.None);

        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldCreateWarehouseWithCorrectName()
    {
        Warehouse? created = null;
        _repo.Setup(r => r.AddAsync(It.IsAny<Warehouse>(), It.IsAny<CancellationToken>()))
             .Callback<Warehouse, CancellationToken>((w, _) => created = w);

        var command = new CreateWarehouseCommand("Central WH", "Main St", "City", "12345", "US", 500m);
        await _handler.Handle(command, CancellationToken.None);

        created!.Name.Should().Be("Central WH");
        created.Capacity.Should().Be(500m);
    }
}
