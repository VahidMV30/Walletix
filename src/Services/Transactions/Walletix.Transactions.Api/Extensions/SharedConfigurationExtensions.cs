namespace Walletix.Transactions.Api.Extensions;

public static class SharedConfigurationExtensions
{
    public static WebApplicationBuilder AddSharedSettings(this WebApplicationBuilder builder)
    {
        builder.Configuration.AddJsonFile(
            Path.Combine(AppContext.BaseDirectory, "appsettings.shared.json"),
            optional: false,
            reloadOnChange: true);

        builder.Configuration.AddEnvironmentVariables();

        return builder;
    }
}
