namespace Corventis.ModuleContracts.Queries;

/// <summary>
/// Kontrakt publiczny modułu WMS — używany przez Sales i Production
/// bez bezpośredniej referencji do modułu WMS.
/// </summary>
public interface IStockQuery
{
    Task<int> GetAvailableQuantityAsync(Guid productId, Guid warehouseId, CancellationToken ct = default);
    Task<bool> IsInStockAsync(Guid productId, Guid warehouseId, int requiredQuantity, CancellationToken ct = default);
}
