var builder = WebApplication.CreateBuilder(args);

builder.AddSharedSettings();

builder.Services.AddWalletInfrastructure(builder.Configuration);
builder.Services.AddWalletApplication();
builder.Services.AddBuildingBlocksApi([typeof(GetPaginatedWalletsEndpoint).Assembly]);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Host.UseSerilog((context, services, configuration) =>
{
    configuration.ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext();
});

var rabbit = builder.Configuration.GetSection("RabbitMQ");
builder.Services.AddHealthChecks()
    .AddSqlServer(
        builder.Configuration.GetConnectionString("Walletix-Wallet")!,
        name: "sqlserver",
        tags: ["ready"])
    .AddRabbitMQ(serviceProvider => new ConnectionFactory
    {
        HostName = rabbit["Host"] ?? "localhost",
        UserName = rabbit["UserName"] ?? "guest",
        Password = rabbit["Password"] ?? "guest"
    }.CreateConnectionAsync(),
        name: "rabbitmq",
        tags: ["ready"]);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseExceptionHandler();

app.UseWalletInfrastructure();

app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/api/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/api/health/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains("ready") });

app.MapCarter();

app.Run();
