namespace NexusWMS.Domain.Exceptions;

/// <summary>
/// Base class for all domain-level exceptions representing business rule violations.
/// </summary>
public abstract class DomainException(string message) : Exception(message);
