using NexusWMS.Domain.ValueObjects;

namespace NexusWMS.Domain.Entities;

/// <summary>
/// Represents a physical warehouse facility that contains locations and stock.
/// </summary>
public sealed class Warehouse : BaseEntity<Guid>
{
    private readonly List<Location> _locations = [];

    /// <summary>Gets the display name of the warehouse.</summary>
    public string Name { get; private set; }

    /// <summary>Gets the physical address of the warehouse.</summary>
    public Address Address { get; private set; }

    /// <summary>Gets the total storage capacity in cubic metres.</summary>
    public decimal Capacity { get; private set; }

    /// <summary>Gets the UTC timestamp when this warehouse record was created.</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Gets a read-only view of the locations within this warehouse.</summary>
    public IReadOnlyCollection<Location> Locations => _locations.AsReadOnly();

    private Warehouse() { Name = string.Empty; Address = null!; }

    /// <summary>
    /// Creates a new <see cref="Warehouse"/> instance.
    /// </summary>
    /// <param name="id">Unique identifier.</param>
    /// <param name="name">Display name of the warehouse.</param>
    /// <param name="address">Physical address.</param>
    /// <param name="capacity">Total storage capacity in cubic metres.</param>
    public Warehouse(Guid id, string name, Address address, decimal capacity)
    {
        Id = id;
        Name = name;
        Address = address;
        Capacity = capacity;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Updates the warehouse name and address.
    /// </summary>
    /// <param name="name">New display name.</param>
    /// <param name="address">New physical address.</param>
    public void UpdateDetails(string name, Address address)
    {
        Name = name;
        Address = address;
    }

    /// <summary>
    /// Adds a location to this warehouse.
    /// </summary>
    /// <param name="location">The location to add.</param>
    public void AddLocation(Location location) => _locations.Add(location);
}
