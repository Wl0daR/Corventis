using MediatR;
using Microsoft.Extensions.Logging;
using NexusWMS.Application.Common.DTOs;
using NexusWMS.Application.Common.Mappings;
using NexusWMS.Domain.Repositories;

namespace NexusWMS.Application.Stock.Queries.GetStockByProduct;

/// <summary>Handles <see cref="GetStockByProductQuery"/>.</summary>
public sealed class GetStockByProductQueryHandler(
    IStockItemRepository stockItemRepository,
    ILogger<GetStockByProductQueryHandler> logger)
    : IRequestHandler<GetStockByProductQuery, IList<StockItemDto>>
{
    /// <inheritdoc/>
    public async Task<IList<StockItemDto>> Handle(GetStockByProductQuery request, CancellationToken cancellationToken)
    {
        logger.LogDebug("Fetching stock for product {ProductId}", request.ProductId);

        var items = await stockItemRepository.GetByProductIdAsync(request.ProductId, cancellationToken);
        return [.. items.Select(s => s.ToDto())];
    }
}
