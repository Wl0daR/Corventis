using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NexusWMS.Domain.Entities;
using NexusWMS.Domain.Repositories;
using NexusWMS.Domain.ValueObjects;

namespace NexusWMS.Infrastructure.Tests;

[Collection("Database")]
public class WarehouseRepositoryTests(DatabaseFixture db) : IClassFixture<DatabaseFixture>
{
    private static Warehouse CreateWarehouse(string name) =>
        new(Guid.NewGuid(), name, new Address("ul. Testowa 1", "Warszawa", "00-001", "PL"), 1000m);

    [Fact]
    public async Task AddAsync_AndGetById_ShouldRoundTrip()
    {
        using var scope = db.CreateServiceProvider().CreateScope();
        var sp = scope.ServiceProvider;
        var repo = sp.GetRequiredService<IWarehouseRepository>();
        var uow = sp.GetRequiredService<IUnitOfWork>();

        var warehouse = CreateWarehouse("WH-RoundTrip");
        await repo.AddAsync(warehouse);
        await uow.SaveChangesAsync();

        var stored = await repo.GetByIdAsync(warehouse.Id);
        stored.Should().NotBeNull();
        stored!.Name.Should().Be("WH-RoundTrip");
        stored.Address.City.Should().Be("Warszawa");
    }

    [Fact]
    public async Task GetAllAsync_ShouldIncludeAddedWarehouses()
    {
        using var scope = db.CreateServiceProvider().CreateScope();
        var sp = scope.ServiceProvider;
        var repo = sp.GetRequiredService<IWarehouseRepository>();
        var uow = sp.GetRequiredService<IUnitOfWork>();

        var w = CreateWarehouse($"WH-GetAll-{Guid.NewGuid():N}");
        await repo.AddAsync(w);
        await uow.SaveChangesAsync();

        var all = await repo.GetAllAsync();
        all.Should().Contain(x => x.Id == w.Id);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenNotFound()
    {
        using var scope = db.CreateServiceProvider().CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IWarehouseRepository>();

        var result = await repo.GetByIdAsync(Guid.NewGuid());
        result.Should().BeNull();
    }

    [Fact]
    public async Task Update_ShouldPersistNameChange()
    {
        using var scope1 = db.CreateServiceProvider().CreateScope();
        var repo1 = scope1.ServiceProvider.GetRequiredService<IWarehouseRepository>();
        var uow1 = scope1.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var warehouse = CreateWarehouse("Original");
        await repo1.AddAsync(warehouse);
        await uow1.SaveChangesAsync();

        using var scope2 = db.CreateServiceProvider().CreateScope();
        var repo2 = scope2.ServiceProvider.GetRequiredService<IWarehouseRepository>();
        var uow2 = scope2.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var loaded = await repo2.GetByIdAsync(warehouse.Id);
        loaded!.UpdateDetails("Updated", loaded.Address);
        repo2.Update(loaded);
        await uow2.SaveChangesAsync();

        using var scope3 = db.CreateServiceProvider().CreateScope();
        var final = await scope3.ServiceProvider.GetRequiredService<IWarehouseRepository>()
            .GetByIdAsync(warehouse.Id);
        final!.Name.Should().Be("Updated");
    }
}
