namespace NexusWMS.Domain.Repositories;

/// <summary>
/// Coordinates the writing of changes to the underlying persistence store as a single transaction.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>
    /// Commits all pending changes in the current unit of work to the store.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The number of state entries written to the store.</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
