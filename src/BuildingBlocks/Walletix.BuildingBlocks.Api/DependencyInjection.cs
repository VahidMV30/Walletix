namespace Walletix.BuildingBlocks.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddBuildingBlocksApi(this IServiceCollection services, Assembly[] assemblies)
    {
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        services.AddCarter(configurator: config =>
        {
            config.WithModules(assemblies.SelectMany(a => a.GetTypes())
                .Where(t => typeof(ICarterModule).IsAssignableFrom(t) && t is { IsAbstract: false, IsInterface: false })
                .ToArray());
        });

        return services;
    }
}
