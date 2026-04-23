using MediatR;
using Microsoft.Extensions.Logging;
using NexusWMS.Domain.Repositories;

namespace NexusWMS.Application.Products.Commands.UpdateProduct;

/// <summary>Handles <see cref="UpdateProductCommand"/>.</summary>
public sealed class UpdateProductCommandHandler(
    IProductRepository productRepository,
    IUnitOfWork unitOfWork,
    ILogger<UpdateProductCommandHandler> logger)
    : IRequestHandler<UpdateProductCommand>
{
    /// <inheritdoc/>
    public async Task Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Product '{request.Id}' not found.");

        product.UpdateDetails(request.Name, request.Description, request.Weight, request.Category);

        productRepository.Update(product);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Updated product {ProductId}", request.Id);
    }
}
