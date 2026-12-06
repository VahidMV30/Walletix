namespace Walletix.BuildingBlocks.Infrastructure.Persistence.Interceptors;

public class AuditableEntityInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        UpdateEntities(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result,
        CancellationToken cancellationToken = new CancellationToken())
    {
        UpdateEntities(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public static void UpdateEntities(DbContext? dbContext)
    {
        if (dbContext is null) return;

        var now = DateTime.UtcNow;

        foreach (var entry in dbContext.ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Added)
            {
                SetIfExists(entry, "CreatedAt", now);
            }
            else if (entry.State == EntityState.Modified)
            {
                SetIfExists(entry, "UpdatedAt", now);
            }
        }
    }

    public static void SetIfExists(EntityEntry entry, string propertyName, DateTime value)
    {
        var property = entry.Metadata.FindProperty(propertyName);

        if (property is null) return;

        entry.Property(propertyName).CurrentValue = value;
    }
}
