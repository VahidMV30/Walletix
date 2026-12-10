namespace Walletix.Wallet.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddWalletInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddBuildingBlocksInfrastructure(configuration, [typeof(DependencyInjection).Assembly]);

        services.AddScoped<AuditableEntityInterceptor>();

        services.AddDbContext<WalletDbContext>((serviceProvider, options) =>
        {
            options.AddInterceptors(serviceProvider.GetRequiredService<AuditableEntityInterceptor>());
            options.UseSqlServer(configuration.GetConnectionString("Walletix-Wallet"));
        });

        services.AddScoped<IDatabaseMigrator, DatabaseMigrator<WalletDbContext>>();

        services.AddScoped<IUnitOfWork>(serviceProvider => serviceProvider.GetRequiredService<WalletDbContext>());

        services.AddScoped<IInboxStore, InboxStore<WalletDbContext>>();
        services.AddScoped<IOutboxWriter>(serviceProvider =>
            new OutboxWriter(serviceProvider.GetRequiredService<WalletDbContext>(), serviceProvider.GetRequiredService<TimeProvider>()));

        services.AddScoped<IWalletsRepository, WalletsRepository>();
        services.AddScoped<IProcessedOperationsRepository, ProcessedOperationsRepository>();

        services.AddHostedService<OutboxProcessorWorker<WalletDbContext>>();

        return services;
    }

    public static WebApplication UseWalletInfrastructure(this WebApplication app)
    {
        app.UseBuildingBlocksInfrastructure().GetAwaiter().GetResult();

        return app;
    }
}
