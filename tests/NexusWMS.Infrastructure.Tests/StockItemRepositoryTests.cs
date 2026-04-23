using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NexusWMS.Domain.Entities;
using NexusWMS.Domain.Repositories;
using NexusWMS.Domain.ValueObjects;
using NexusWMS.Infrastructure.Persistence;

namespace NexusWMS.Infrastructure.Tests;

[Collection("Database")]
public class StockItemRepositoryTests(DatabaseFixture db) : IClassFixture<DatabaseFixture>
{
    private async Task<(Guid productId, Guid locationId)> SeedPrerequisitesAsync(IServiceProvider sp)
    {
        var ctx = sp.GetRequiredService<NexusWmsDbContext>();
        var warehouseId = Guid.NewGuid();
        var locationId = Guid.NewGuid();
        var productId = Guid.NewGuid();

        var warehouse = new Warehouse(warehouseId, $"WH-{warehouseId:N}",
            new Address("St", "City", "00-000", "PL"), 500m);
        warehouse.AddLocation(new Location(locationId, warehouseId, "A", 1, 1, 200m));
        ctx.Warehouses.Add(warehouse);
        ctx.Products.Add(new Product(productId, new SKU($"SKU{productId:N}"[..10].ToUpper()), "Stock Prod", null, "1", 1m, "T"));
        await ctx.SaveChangesAsync();
        return (productId, locationId);
    }

    [Fact]
    public async Task AddAsync_AndGetById_ShouldRoundTrip()
    {
        using var scope = db.CreateServiceProvider().CreateScope();
        var sp = scope.ServiceProvider;
        var (productId, locationId) = await SeedPrerequisitesAsync(sp);

        var repo = sp.GetRequiredService<IStockItemRepository>();
        var uow = sp.GetRequiredService<IUnitOfWork>();
        var item = new StockItem(Guid.NewGuid(), productId, locationId, new Quantity(25));
        await repo.AddAsync(item);
        await uow.SaveChangesAsync();

        var stored = await repo.GetByIdAsync(item.Id);
        stored.Should().NotBeNull();
        stored!.Quantity.Value.Should().Be(25);
    }

    [Fact]
    public async Task GetByProductAndLocationAsync_ShouldReturnItem()
    {
        using var scope = db.CreateServiceProvider().CreateScope();
        var sp = scope.ServiceProvider;
        var (productId, locationId) = await SeedPrerequisitesAsync(sp);

        var repo = sp.GetRequiredService<IStockItemRepository>();
        var uow = sp.GetRequiredService<IUnitOfWork>();
        var item = new StockItem(Guid.NewGuid(), productId, locationId, new Quantity(7));
        await repo.AddAsync(item);
        await uow.SaveChangesAsync();

        var found = await repo.GetByProductAndLocationAsync(productId, locationId);
        found.Should().NotBeNull();
        found!.Quantity.Value.Should().Be(7);
    }

    [Fact]
    public async Task GetByLocationIdAsync_ShouldReturnItems()
    {
        using var scope = db.CreateServiceProvider().CreateScope();
        var sp = scope.ServiceProvider;
        var (productId, locationId) = await SeedPrerequisitesAsync(sp);

        var repo = sp.GetRequiredService<IStockItemRepository>();
        var uow = sp.GetRequiredService<IUnitOfWork>();
        var item = new StockItem(Guid.NewGuid(), productId, locationId, new Quantity(3));
        await repo.AddAsync(item);
        await uow.SaveChangesAsync();

        var items = await repo.GetByLocationIdAsync(locationId);
        items.Should().Contain(s => s.ProductId == productId);
    }
}
