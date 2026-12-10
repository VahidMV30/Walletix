namespace Walletix.BuildingBlocks.Infrastructure.BackgroundServices;

public class OutboxProcessorWorker<TDbContext>(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<OutboxProcessorWorker<TDbContext>> logger,
    TimeProvider timeProvider) : BackgroundService where TDbContext : DbContext
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(10);
    private const int BatchSize = 30;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);

        try
        {
            do
            {
                try
                {
                    await ProcessBatchAsync(stoppingToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    logger.LogError(ex, "Outbox processing failed");
                }
            } while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException)
        {

        }
    }

    private async Task ProcessBatchAsync(CancellationToken cancellationToken)
    {
        using var scope = serviceScopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<TDbContext>();
        var publishEndpoint = scope.ServiceProvider.GetRequiredService<IPublishEndpoint>();

        var messages = await dbContext.Set<OutboxMessage>()
            .Where(x => x.ProcessedAt == null)
            .OrderBy(x => x.CreatedAt)
            .Take(BatchSize)
            .ToListAsync(cancellationToken);

        foreach (var message in messages)
        {
            try
            {
                var eventType = Type.GetType(message.Type);
                if (eventType is null)
                {
                    logger.LogError("Outbox type {Type} not found (message {Id})", message.Type, message.Id);
                    continue;
                }

                var payload = JsonSerializer.Deserialize(message.Payload, eventType)!;

                await publishEndpoint.Publish(payload, eventType, ctx =>
                {
                    ctx.MessageId = message.Id;
                    ctx.Mandatory = true;
                }, cancellationToken);

                message.ProcessedAt = timeProvider.GetUtcNow().UtcDateTime;
                await dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Failed to publish outbox message {Id}", message.Id);
            }
        }
    }
}
