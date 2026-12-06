namespace Walletix.Identity.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddIdentityInfrastructure(this IServiceCollection services, IConfiguration configuration, Assembly[] consumerAssemblies)
    {
        services.AddBuildingBlocksInfrastructure(configuration, consumerAssemblies);

        services.AddScoped<AuditableEntityInterceptor>();

        services.AddDbContext<IdentityDbContext>((serviceProvider, options) =>
        {
            options.AddInterceptors(serviceProvider.GetRequiredService<AuditableEntityInterceptor>());
            options.UseSqlServer(configuration.GetConnectionString("Walletix-Identity"));
        });

        services.AddScoped<IDatabaseMigrator, DatabaseMigrator<IdentityDbContext>>();
        services.AddScoped<IDataSeeder, IdentityDataSeeder>();

        services.AddScoped<IUnitOfWork>(serviceProvider => serviceProvider.GetRequiredService<IdentityDbContext>());

        services.AddSingleton(TimeProvider.System);
        services.AddHostedService<RefreshTokenCleanupWorker>();

        services.AddScoped<ISecurityService, SecurityService>();

        services.AddScoped<IRolesRepository, RolesRepository>();
        services.AddScoped<IUsersRepository, UsersRepository>();
        services.AddScoped<IRefreshTokensRepository, RefreshTokensRepository>();

        services.AddScoped<IOutboxWriter>(serviceProvider =>
            new OutboxWriter(serviceProvider.GetRequiredService<IdentityDbContext>(), serviceProvider.GetRequiredService<TimeProvider>()));

        services.AddHostedService<OutboxProcessorWorker<IdentityDbContext>>();

        return services;
    }

    public static WebApplication UseIdentityInfrastructure(this WebApplication app)
    {
        app.UseBuildingBlocksInfrastructure().GetAwaiter().GetResult();

        return app;
    }
}
