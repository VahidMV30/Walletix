namespace Walletix.BuildingBlocks.Infrastructure.Persistence.Repositories;

public class InboxStore<TContext>(TContext dbContext) : IInboxStore where TContext : DbContext
{
    public async Task<bool> ExistsAsync(Guid messageId, CancellationToken cancellationToken)
    {
        return await dbContext.Set<InboxMessage>().AnyAsync(x => x.MessageId == messageId, cancellationToken);
    }

    public async Task AddAsync(Guid messageId, string type, CancellationToken cancellationToken)
    {
        await dbContext.Set<InboxMessage>().AddAsync(new InboxMessage
        {
            MessageId = messageId,
            Type = type,
            ProcessedAt = DateTime.UtcNow
        }, cancellationToken);
    }
}
