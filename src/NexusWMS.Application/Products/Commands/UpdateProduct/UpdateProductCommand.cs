using MediatR;

namespace NexusWMS.Application.Products.Commands.UpdateProduct;

/// <summary>Command that updates mutable attributes of an existing product.</summary>
public sealed record UpdateProductCommand(
    Guid Id,
    string Name,
    string? Description,
    decimal Weight,
    string Category) : IRequest;
