namespace Corventis.SharedKernel.Exceptions;

public class BusinessRuleViolationException(string rule, string message)
    : DomainException($"Business rule '{rule}' violated: {message}") { }
