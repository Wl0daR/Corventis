using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NexusWMS.Domain.Entities;

namespace NexusWMS.Infrastructure.Persistence;

/// <summary>
/// Primary EF Core <see cref="DbContext"/> for the NexusWMS system.
/// Inherits from <see cref="IdentityDbContext{TUser}"/> to include ASP.NET Core Identity tables
/// (AspNetUsers, AspNetRoles, AspNetUserRoles, etc.) alongside WMS domain tables.
/// </summary>
public sealed class NexusWmsDbContext(DbContextOptions<NexusWmsDbContext> options)
    : IdentityDbContext<AppUser>(options)
{
    /// <summary>Gets or sets warehouses.</summary>
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();

    /// <summary>Gets or sets warehouse locations.</summary>
    public DbSet<Location> Locations => Set<Location>();

    /// <summary>Gets or sets products.</summary>
    public DbSet<Product> Products => Set<Product>();

    /// <summary>Gets or sets stock items.</summary>
    public DbSet<StockItem> StockItems => Set<StockItem>();

    /// <summary>Gets or sets receiving orders.</summary>
    public DbSet<ReceivingOrder> ReceivingOrders => Set<ReceivingOrder>();

    /// <summary>Gets or sets receiving order lines.</summary>
    public DbSet<ReceivingOrderLine> ReceivingOrderLines => Set<ReceivingOrderLine>();

    /// <summary>Gets or sets picking orders.</summary>
    public DbSet<PickingOrder> PickingOrders => Set<PickingOrder>();

    /// <summary>Gets or sets picking order lines.</summary>
    public DbSet<PickingOrderLine> PickingOrderLines => Set<PickingOrderLine>();

    /// <inheritdoc/>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NexusWmsDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
