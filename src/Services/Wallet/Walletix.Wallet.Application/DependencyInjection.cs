namespace Walletix.Wallet.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddWalletApplication(this IServiceCollection services)
    {
        services.AddBuildingBlocksApplication([typeof(CreateWalletCommand).Assembly]);

        return services;
    }
}
