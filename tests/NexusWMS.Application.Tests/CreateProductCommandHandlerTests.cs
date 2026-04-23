using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NexusWMS.Application.Products.Commands.CreateProduct;
using NexusWMS.Domain.Entities;
using NexusWMS.Domain.Repositories;

namespace NexusWMS.Application.Tests;

public class CreateProductCommandHandlerTests
{
    private readonly Mock<IProductRepository> _repo = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly CreateProductCommandHandler _handler;

    public CreateProductCommandHandlerTests()
    {
        _handler = new CreateProductCommandHandler(
            _repo.Object, _uow.Object,
            NullLogger<CreateProductCommandHandler>.Instance);
    }

    [Fact]
    public async Task Handle_ShouldReturnNewGuid()
    {
        var command = new CreateProductCommand("PROD-001", "Widget", null, "1234567890", 0.5m, "Electronics");

        var id = await _handler.Handle(command, CancellationToken.None);

        id.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public async Task Handle_ShouldCallAddAsync()
    {
        var command = new CreateProductCommand("PROD-001", "Widget", null, "1234567890", 0.5m, "Electronics");

        await _handler.Handle(command, CancellationToken.None);

        _repo.Verify(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldSaveChanges()
    {
        var command = new CreateProductCommand("PROD-001", "Widget", null, "1234567890", 0.5m, "Electronics");

        await _handler.Handle(command, CancellationToken.None);

        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldCreateProductWithCorrectSku()
    {
        Product? created = null;
        _repo.Setup(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
             .Callback<Product, CancellationToken>((p, _) => created = p);

        var command = new CreateProductCommand("WIDGET-A1", "Widget A1", "Desc", "9999", 1.0m, "Tools");
        await _handler.Handle(command, CancellationToken.None);

        created!.SKU.Value.Should().Be("WIDGET-A1");
        created.Name.Should().Be("Widget A1");
    }
}
