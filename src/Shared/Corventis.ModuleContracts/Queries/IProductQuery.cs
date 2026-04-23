namespace Corventis.ModuleContracts.Queries;

public record ProductSummaryDto(Guid Id, string Name, string Sku, string Unit, bool IsActive);

public interface IProductQuery
{
    Task<ProductSummaryDto?> GetProductSummaryAsync(Guid productId, CancellationToken ct = default);
    Task<bool> ExistsAsync(Guid productId, CancellationToken ct = default);
}
