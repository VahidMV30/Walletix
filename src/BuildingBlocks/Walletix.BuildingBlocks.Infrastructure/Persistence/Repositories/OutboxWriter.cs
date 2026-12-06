namespace Walletix.BuildingBlocks.Infrastructure.Persistence.Repositories;

public class OutboxWriter(DbContext dbContext, TimeProvider timeProvider) : IOutboxWriter
{
    public async Task WriteAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken) where TEvent : class
    {
        await dbContext.Set<OutboxMessage>().AddAsync(new OutboxMessage
        {
            Id = Guid.NewGuid(),
            Type = typeof(TEvent).AssemblyQualifiedName!,
            Payload = JsonSerializer.Serialize(integrationEvent),
            CreatedAt = timeProvider.GetUtcNow().UtcDateTime
        }, cancellationToken);
    }
}
