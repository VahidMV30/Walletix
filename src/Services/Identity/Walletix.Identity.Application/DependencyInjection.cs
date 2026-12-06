namespace Walletix.Identity.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddIdentityApplication(this IServiceCollection services)
    {
        services.AddBuildingBlocksApplication([typeof(RegisterCommand).Assembly]);

        return services;
    }
}
