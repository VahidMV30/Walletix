namespace Walletix.Identity.Infrastructure.BackgroundServices;

public class RefreshTokenCleanupWorker(IServiceScopeFactory serviceScopeFactory, TimeProvider timeProvider, ILogger<RefreshTokenCleanupWorker> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromHours(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);

        try
        {
            do
            {
                try
                {
                    var now = timeProvider.GetUtcNow().UtcDateTime;

                    using var scope = serviceScopeFactory.CreateScope();
                    var dbContext = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();

                    var deleted = await dbContext.RefreshTokens
                        .Where(x => x.ExpiresAt < now || x.RevokedAt != null)
                        .ExecuteDeleteAsync(stoppingToken);

                    logger.LogInformation("Deleted {Count} old refresh tokens.", deleted);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    logger.LogError(ex, "Refresh token cleanup failed");
                }
            } while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException)
        {

        }
    }
}
