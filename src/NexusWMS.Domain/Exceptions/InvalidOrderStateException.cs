namespace NexusWMS.Domain.Exceptions;

/// <summary>Thrown when an operation is attempted on an order that is in an invalid state.</summary>
public sealed class InvalidOrderStateException(Guid orderId, string currentState, string attemptedOperation)
    : DomainException($"Cannot perform '{attemptedOperation}' on order '{orderId}' in state '{currentState}'.")
{
    /// <summary>Gets the order identifier.</summary>
    public Guid OrderId { get; } = orderId;

    /// <summary>Gets the current state of the order.</summary>
    public string CurrentState { get; } = currentState;

    /// <summary>Gets the operation that was attempted.</summary>
    public string AttemptedOperation { get; } = attemptedOperation;
}
