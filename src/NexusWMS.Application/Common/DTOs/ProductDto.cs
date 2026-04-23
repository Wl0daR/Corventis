namespace NexusWMS.Application.Common.DTOs;

/// <summary>Read model for a product.</summary>
public sealed record ProductDto(
    Guid Id,
    string SKU,
    string Name,
    string? Description,
    string Barcode,
    decimal Weight,
    string Category,
    DateTime CreatedAt);
