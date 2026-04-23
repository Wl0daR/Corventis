using MediatR;
using Microsoft.Extensions.Logging;
using NexusWMS.Domain.Entities;
using NexusWMS.Domain.Repositories;
using NexusWMS.Domain.ValueObjects;

namespace NexusWMS.Application.Products.Commands.CreateProduct;

/// <summary>Handles <see cref="CreateProductCommand"/>.</summary>
public sealed class CreateProductCommandHandler(
    IProductRepository productRepository,
    IUnitOfWork unitOfWork,
    ILogger<CreateProductCommandHandler> logger)
    : IRequestHandler<CreateProductCommand, Guid>
{
    /// <inheritdoc/>
    public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var id = Guid.NewGuid();
        var sku = new SKU(request.SKU);
        var product = new Product(id, sku, request.Name, request.Description, request.Barcode, request.Weight, request.Category);

        await productRepository.AddAsync(product, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Created product {ProductId} SKU={SKU}", id, request.SKU);
        return id;
    }
}
