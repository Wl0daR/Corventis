using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NexusWMS.Domain.Entities;
using NexusWMS.Domain.ValueObjects;

namespace NexusWMS.Infrastructure.Persistence.Seeders;

/// <summary>
/// Seeds the database with baseline reference data (warehouses, locations, products, stock)
/// and a default admin user on first run. Safe to call on every startup.
/// </summary>
public sealed class DatabaseSeeder(
    NexusWmsDbContext context,
    UserManager<AppUser> userManager,
    RoleManager<IdentityRole> roleManager,
    ILogger<DatabaseSeeder> logger)
{
    // Deterministic GUIDs so re-seeds are idempotent
    private static readonly Guid _warehouse1Id = new("11111111-0000-0000-0000-000000000001");
    private static readonly Guid _warehouse2Id = new("11111111-0000-0000-0000-000000000002");

    /// <summary>
    /// Applies any pending migrations and seeds reference data if the database is empty.
    /// </summary>
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await context.Database.MigrateAsync(cancellationToken);

        await SeedRolesAsync();
        await SeedAdminUserAsync();

        if (await context.Warehouses.AnyAsync(cancellationToken))
        {
            logger.LogInformation("Database already seeded — skipping.");
            return;
        }

        logger.LogInformation("Seeding database with reference data...");

        var warehouses = CreateWarehouses();
        await context.Warehouses.AddRangeAsync(warehouses, cancellationToken);

        var products = CreateProducts();
        await context.Products.AddRangeAsync(products, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);

        var stock = CreateStock(warehouses, products);
        await context.StockItems.AddRangeAsync(stock, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Seeding complete: {Warehouses} warehouses, {Products} products, {Stock} stock items.",
            warehouses.Count, products.Count, stock.Count);
    }

    private async Task SeedRolesAsync()
    {
        string[] roles = ["Admin", "Manager", "Operator"];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
                logger.LogInformation("Created role: {Role}", role);
            }
        }
    }

    private async Task SeedAdminUserAsync()
    {
        const string adminEmail = "admin@nexuswms.local";
        const string adminPassword = "Admin123!";

        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin is not null) return;

        admin = new AppUser
        {
            UserName    = adminEmail,
            Email       = adminEmail,
            DisplayName = "Administrator",
            EmailConfirmed = true,
        };

        var result = await userManager.CreateAsync(admin, adminPassword);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(admin, "Admin");
            logger.LogInformation("Created default admin user: {Email}", adminEmail);
        }
        else
        {
            logger.LogError("Failed to create admin user: {Errors}",
                string.Join(", ", result.Errors.Select(e => e.Description)));
        }
    }

    private static List<Warehouse> CreateWarehouses()
    {
        var w1 = new Warehouse(
            _warehouse1Id,
            "Warsaw Central",
            new Address("ul. Magazynowa 1", "Warszawa", "00-001", "PL"),
            50_000m);

        // Add 10 locations: aisles A–B, rows 1–5, level 1
        foreach (var aisle in new[] { "A", "B" })
        {
            for (var row = 1; row <= 5; row++)
            {
                w1.AddLocation(new Location(
                    Guid.NewGuid(), _warehouse1Id, aisle, row, level: 1, maxWeight: 500m));
            }
        }

        var w2 = new Warehouse(
            _warehouse2Id,
            "Kraków South",
            new Address("ul. Przemysłowa 42", "Kraków", "30-002", "PL"),
            30_000m);

        foreach (var aisle in new[] { "A", "B" })
        {
            for (var row = 1; row <= 5; row++)
            {
                w2.AddLocation(new Location(
                    Guid.NewGuid(), _warehouse2Id, aisle, row, level: 1, maxWeight: 300m));
            }
        }

        return [w1, w2];
    }

    private static List<Product> CreateProducts()
    {
        var catalogue = new (string Sku, string Name, string Barcode, decimal Weight, string Category)[]
        {
            ("ELEC-LAPTOP-001",  "Laptop Pro 15",          "5901234567001", 2.1m,  "Electronics"),
            ("ELEC-LAPTOP-002",  "Laptop Air 13",          "5901234567002", 1.4m,  "Electronics"),
            ("ELEC-PHONE-001",   "Smartphone X",           "5901234567003", 0.2m,  "Electronics"),
            ("ELEC-PHONE-002",   "Smartphone Lite",        "5901234567004", 0.18m, "Electronics"),
            ("ELEC-TABLET-001",  "Tablet 10",              "5901234567005", 0.55m, "Electronics"),
            ("FURN-CHAIR-001",   "Office Chair Ergon",     "5901234567006", 12.0m, "Furniture"),
            ("FURN-CHAIR-002",   "Gaming Chair Pro",       "5901234567007", 14.5m, "Furniture"),
            ("FURN-DESK-001",    "Standing Desk 160",      "5901234567008", 35.0m, "Furniture"),
            ("FURN-DESK-002",    "Corner Desk Premium",    "5901234567009", 42.0m, "Furniture"),
            ("FURN-SHELF-001",   "Bookcase 5-Shelf",       "5901234567010", 18.0m, "Furniture"),
            ("FOOD-COFFEE-001",  "Ground Coffee 1kg",      "5901234567011", 1.0m,  "Food"),
            ("FOOD-COFFEE-002",  "Instant Coffee 200g",    "5901234567012", 0.22m, "Food"),
            ("FOOD-TEA-001",     "Green Tea 100x2g",       "5901234567013", 0.24m, "Food"),
            ("FOOD-TEA-002",     "Black Tea 100x2g",       "5901234567014", 0.24m, "Food"),
            ("FOOD-WATER-001",   "Sparkling Water 1.5L",   "5901234567015", 1.6m,  "Food"),
            ("TOOL-DRILL-001",   "Cordless Drill 18V",     "5901234567016", 2.3m,  "Tools"),
            ("TOOL-SAW-001",     "Circular Saw 1400W",     "5901234567017", 4.2m,  "Tools"),
            ("TOOL-WRENCH-001",  "Torque Wrench Set",      "5901234567018", 1.8m,  "Tools"),
            ("CLOTH-SHIRT-001",  "Men's T-Shirt M",        "5901234567019", 0.25m, "Clothing"),
            ("CLOTH-PANTS-001",  "Cargo Pants L",          "5901234567020", 0.62m, "Clothing"),
        };

        return [.. catalogue.Select(c => new Product(
            Guid.NewGuid(),
            new SKU(c.Sku),
            c.Name,
            description: null,
            c.Barcode,
            c.Weight,
            c.Category))];
    }

    private static List<StockItem> CreateStock(List<Warehouse> warehouses, List<Product> products)
    {
        var stock = new List<StockItem>();
        var w1Locations = warehouses[0].Locations.ToArray();
        var w2Locations = warehouses[1].Locations.ToArray();

        for (var i = 0; i < products.Count; i++)
        {
            // First 10 products stocked in warehouse 1, second 10 in warehouse 2
            var location = i < 10 ? w1Locations[i % w1Locations.Length] : w2Locations[i % w2Locations.Length];

            stock.Add(new StockItem(
                Guid.NewGuid(),
                products[i].Id,
                location.Id,
                new Quantity(100 + i * 5)));
        }

        return stock;
    }
}
