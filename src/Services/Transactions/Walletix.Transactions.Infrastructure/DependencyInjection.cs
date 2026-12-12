namespace Walletix.Transactions.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddTransactionsInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddBuildingBlocksInfrastructure(configuration, [typeof(DependencyInjection).Assembly]);

        services.AddScoped<AuditableEntityInterceptor>();
        services.AddDbContext<TransactionsDbContext>((serviceProvider, options) =>
        {
            options.AddInterceptors(serviceProvider.GetRequiredService<AuditableEntityInterceptor>());
            options.UseSqlServer(configuration.GetConnectionString("Walletix-Transactions"));
        });

        services.AddScoped<IDatabaseMigrator, DatabaseMigrator<TransactionsDbContext>>();

        services.AddScoped<IUnitOfWork>(serviceProvider => serviceProvider.GetRequiredService<TransactionsDbContext>());

        services.AddScoped<IInboxStore, InboxStore<TransactionsDbContext>>();
        services.AddScoped<ITransactionsRepository, TransactionsRepository>();

        return services;
    }

    public static WebApplication UseTransactionsInfrastructure(this WebApplication app)
    {
        app.UseBuildingBlocksInfrastructure().GetAwaiter().GetResult();

        return app;
    }
}
