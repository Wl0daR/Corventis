namespace NexusWMS.Domain.Enums;

/// <summary>Represents the lifecycle status of a receiving order.</summary>
public enum ReceivingOrderStatus
{
    /// <summary>Order has been created and is awaiting goods.</summary>
    Pending,

    /// <summary>Goods are being received and checked.</summary>
    InProgress,

    /// <summary>All lines have been received and the order is closed.</summary>
    Completed,

    /// <summary>Order was cancelled before receipt.</summary>
    Cancelled
}
