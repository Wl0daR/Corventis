using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace NexusWMS.Infrastructure.Persistence.Interceptors;

/// <summary>
/// EF Core save-changes interceptor that automatically stamps <c>CreatedAt</c> on
/// newly added entities and <c>LastUpdated</c> (or any DateTime property named that)
/// on modified entities, using <see cref="TimeProvider"/> instead of <c>DateTime.UtcNow</c>.
/// </summary>
public sealed class AuditableEntityInterceptor(TimeProvider timeProvider) : SaveChangesInterceptor
{
    /// <inheritdoc/>
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        StampEntities(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    /// <inheritdoc/>
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        StampEntities(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void StampEntities(DbContext? context)
    {
        if (context is null) return;

        var now = timeProvider.GetUtcNow().UtcDateTime;

        foreach (var entry in context.ChangeTracker.Entries())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    TrySetProperty(entry, "CreatedAt", now);
                    TrySetProperty(entry, "LastUpdated", now);
                    break;

                case EntityState.Modified:
                    TrySetProperty(entry, "LastUpdated", now);
                    break;
            }
        }
    }

    private static void TrySetProperty(Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry, string propertyName, DateTime value)
    {
        var prop = entry.Metadata.FindProperty(propertyName);
        if (prop is not null)
            entry.Property(propertyName).CurrentValue = value;
    }
}
