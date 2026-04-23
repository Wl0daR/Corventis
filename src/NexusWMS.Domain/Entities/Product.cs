using NexusWMS.Domain.ValueObjects;

namespace NexusWMS.Domain.Entities;

/// <summary>
/// Represents a product that can be stored and managed within the warehouse system.
/// </summary>
public sealed class Product : BaseEntity<Guid>
{
    /// <summary>Gets the Stock Keeping Unit identifier.</summary>
    public SKU SKU { get; private set; }

    /// <summary>Gets the display name of the product.</summary>
    public string Name { get; private set; }

    /// <summary>Gets the optional product description.</summary>
    public string? Description { get; private set; }

    /// <summary>Gets the barcode (EAN/UPC) of the product.</summary>
    public string Barcode { get; private set; }

    /// <summary>Gets the weight of a single unit in kilograms.</summary>
    public decimal Weight { get; private set; }

    /// <summary>Gets the product category.</summary>
    public string Category { get; private set; }

    /// <summary>Gets the UTC timestamp when this product record was created.</summary>
    public DateTime CreatedAt { get; private set; }

    private Product() { SKU = null!; Name = string.Empty; Barcode = string.Empty; Category = string.Empty; }

    /// <summary>
    /// Creates a new <see cref="Product"/> instance.
    /// </summary>
    /// <param name="id">Unique identifier.</param>
    /// <param name="sku">Stock Keeping Unit value object.</param>
    /// <param name="name">Display name.</param>
    /// <param name="description">Optional description.</param>
    /// <param name="barcode">EAN/UPC barcode string.</param>
    /// <param name="weight">Weight per unit in kg.</param>
    /// <param name="category">Product category.</param>
    public Product(Guid id, SKU sku, string name, string? description, string barcode, decimal weight, string category)
    {
        Id = id;
        SKU = sku;
        Name = name;
        Description = description;
        Barcode = barcode;
        Weight = weight;
        Category = category;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Updates mutable product details.
    /// </summary>
    /// <param name="name">New display name.</param>
    /// <param name="description">New description.</param>
    /// <param name="weight">New weight in kg.</param>
    /// <param name="category">New category.</param>
    public void UpdateDetails(string name, string? description, decimal weight, string category)
    {
        Name = name;
        Description = description;
        Weight = weight;
        Category = category;
    }
}
