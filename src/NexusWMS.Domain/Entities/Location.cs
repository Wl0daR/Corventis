using NexusWMS.Domain.Exceptions;

namespace NexusWMS.Domain.Entities;

/// <summary>
/// Represents a specific storage slot within a warehouse, identified by aisle, row and level.
/// </summary>
public sealed class Location : BaseEntity<Guid>
{
    /// <summary>Gets the identifier of the warehouse this location belongs to.</summary>
    public Guid WarehouseId { get; private set; }

    /// <summary>Gets the aisle label (e.g. "A", "B").</summary>
    public string Aisle { get; private set; }

    /// <summary>Gets the row number within the aisle.</summary>
    public int Row { get; private set; }

    /// <summary>Gets the vertical level (shelf) within the row.</summary>
    public int Level { get; private set; }

    /// <summary>Gets the maximum weight in kilograms this location can hold.</summary>
    public decimal MaxWeight { get; private set; }

    /// <summary>Gets whether the location currently holds stock.</summary>
    public bool IsOccupied { get; private set; }

    private Location() { Aisle = string.Empty; }

    /// <summary>
    /// Creates a new <see cref="Location"/> instance.
    /// </summary>
    /// <param name="id">Unique identifier.</param>
    /// <param name="warehouseId">Owning warehouse identifier.</param>
    /// <param name="aisle">Aisle label.</param>
    /// <param name="row">Row number.</param>
    /// <param name="level">Shelf level.</param>
    /// <param name="maxWeight">Maximum supported weight in kg.</param>
    public Location(Guid id, Guid warehouseId, string aisle, int row, int level, decimal maxWeight)
    {
        Id = id;
        WarehouseId = warehouseId;
        Aisle = aisle;
        Row = row;
        Level = level;
        MaxWeight = maxWeight;
        IsOccupied = false;
    }

    /// <summary>
    /// Marks this location as occupied.
    /// </summary>
    /// <exception cref="LocationOccupiedException">Thrown when the location is already occupied.</exception>
    public void Occupy()
    {
        if (IsOccupied)
            throw new LocationOccupiedException(Id);

        IsOccupied = true;
    }

    /// <summary>Marks this location as vacant.</summary>
    public void Vacate() => IsOccupied = false;

    /// <summary>Returns a human-readable label for this location (e.g. "A-03-02").</summary>
    public string Label => $"{Aisle}-{Row:D2}-{Level:D2}";
}
