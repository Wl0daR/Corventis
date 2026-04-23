using MediatR;

namespace NexusWMS.Application.Products.Commands.CreateProduct;

/// <summary>Command that registers a new product in the catalogue and returns its identifier.</summary>
public sealed record CreateProductCommand(
    string SKU,
    string Name,
    string? Description,
    string Barcode,
    decimal Weight,
    string Category) : IRequest<Guid>;
