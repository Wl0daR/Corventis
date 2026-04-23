using NexusWMS.Domain.Repositories;

namespace NexusWMS.Infrastructure.Persistence;

/// <summary>
/// EF Core implementation of <see cref="IUnitOfWork"/> that delegates to
/// <see cref="NexusWmsDbContext.SaveChangesAsync"/>.
/// </summary>
internal sealed class UnitOfWork(NexusWmsDbContext context) : IUnitOfWork
{
    /// <inheritdoc/>
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
