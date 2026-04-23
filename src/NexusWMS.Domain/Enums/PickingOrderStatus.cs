namespace NexusWMS.Domain.Enums;

/// <summary>Represents the lifecycle status of a picking order.</summary>
public enum PickingOrderStatus
{
    /// <summary>Order has been created and is waiting to be assigned.</summary>
    Pending,

    /// <summary>A picker has been assigned and is collecting items.</summary>
    InProgress,

    /// <summary>All lines have been picked and the order is closed.</summary>
    Completed,

    /// <summary>Order was cancelled before completion.</summary>
    Cancelled
}
