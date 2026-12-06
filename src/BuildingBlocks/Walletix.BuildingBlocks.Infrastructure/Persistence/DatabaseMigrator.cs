namespace Walletix.BuildingBlocks.Infrastructure.Persistence;

public class DatabaseMigrator<TContext>(TContext dbContext) : IDatabaseMigrator where TContext : DbContext
{
    public async Task MigrateAsync(CancellationToken cancellationToken)
    {
        await dbContext.Database.MigrateAsync(cancellationToken);
    }
}
