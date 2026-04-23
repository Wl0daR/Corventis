using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NexusWMS.Domain.Entities;
using NexusWMS.Domain.Repositories;
using NexusWMS.Domain.ValueObjects;

namespace NexusWMS.Infrastructure.Tests;

[Collection("Database")]
public class ProductRepositoryTests(DatabaseFixture db) : IClassFixture<DatabaseFixture>
{
    [Fact]
    public async Task AddAsync_AndGetById_ShouldRoundTrip()
    {
        using var scope = db.CreateServiceProvider().CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IProductRepository>();
        var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var product = new Product(Guid.NewGuid(), new SKU("INTGTEST01"), "Integration Test", null, "0001", 1m, "Test");

        await repo.AddAsync(product);
        await uow.SaveChangesAsync();

        var stored = await repo.GetByIdAsync(product.Id);
        stored.Should().NotBeNull();
        stored!.SKU.Value.Should().Be("INTGTEST01");
    }

    [Fact]
    public async Task GetBySkuAsync_ShouldReturnProduct()
    {
        using var scope = db.CreateServiceProvider().CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IProductRepository>();
        var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var sku = new SKU("SKUTEST99");
        var product = new Product(Guid.NewGuid(), sku, "SKU Test", null, "9999", 2m, "Test");
        await repo.AddAsync(product);
        await uow.SaveChangesAsync();

        var found = await repo.GetBySkuAsync(sku);
        found.Should().NotBeNull();
        found!.Name.Should().Be("SKU Test");
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenNotExists()
    {
        using var scope = db.CreateServiceProvider().CreateScope();
        var result = await scope.ServiceProvider.GetRequiredService<IProductRepository>()
            .GetByIdAsync(Guid.NewGuid());
        result.Should().BeNull();
    }
}
