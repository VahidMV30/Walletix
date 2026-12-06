namespace Walletix.BuildingBlocks.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddBuildingBlocksInfrastructure(this IServiceCollection services, IConfiguration configuration, Assembly[] consumerAssemblies)
    {
        services.AddMassTransit(busConfigurator =>
        {
            if (consumerAssemblies.Length > 0) busConfigurator.AddConsumers(consumerAssemblies);

            busConfigurator.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(configuration.GetValue<string>("RabbitMQ:Host") ?? "localhost", "/", host =>
                {
                    host.Username(configuration["RabbitMQ:UserName"] ?? "guest");
                    host.Password(configuration["RabbitMQ:Password"] ?? "guest");
                });

                cfg.UseMessageRetry(x => x.Interval(3, TimeSpan.FromSeconds(3)));

                cfg.ConfigureEndpoints(context, new KebabCaseEndpointNameFormatter("wallet", false));
            });
        });

        services.AddHttpContextAccessor();

        services.AddScoped<ICurrentUser, CurrentUser>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(o =>
            {
                o.MapInboundClaims = false;
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = configuration.GetValue<string>("AuthSettings:Jwt:Issuer"),
                    ValidateAudience = true,
                    ValidAudience = configuration.GetValue<string>("AuthSettings:Jwt:Audience"),
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration.GetValue<string>("AuthSettings:Jwt:SecretKey")!)),
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    ClockSkew = TimeSpan.Zero,
                    NameClaimType = "sub",
                    RoleClaimType = ClaimTypes.Role
                };
            });

        services.AddAuthorization();

        return services;
    }

    public static async Task UseBuildingBlocksInfrastructure(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        var serviceProvider = scope.ServiceProvider;

        foreach (var databaseMigrator in serviceProvider.GetServices<IDatabaseMigrator>()) await databaseMigrator.MigrateAsync(CancellationToken.None);

        foreach (var dataSeeder in serviceProvider.GetServices<IDataSeeder>()) await dataSeeder.SeedAllAsync();
    }
}
