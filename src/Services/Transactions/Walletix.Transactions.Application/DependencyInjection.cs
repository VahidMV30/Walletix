namespace Walletix.Transactions.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddTransactionsApplication(this IServiceCollection services)
    {
        services.AddBuildingBlocksApplication([typeof(RecordCreditCommand).Assembly]);

        return services;
    }
}
