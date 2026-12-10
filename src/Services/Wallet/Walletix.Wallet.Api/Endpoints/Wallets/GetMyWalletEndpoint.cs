namespace Walletix.Wallet.Api.Endpoints.Wallets;

public class GetMyWalletEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/wallets/me", async (ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetMyWalletQuery(), cancellationToken);

            return result.Match(Results.Ok, errors => errors.ToProblem());
        })
        .RequireAuthorization(policy => policy.RequireRole(ApplicationRoles.User))
        .WithTags("Wallet")
        .WithSummary("Get my wallet. Auth: Required | Role: any authenticated user");
    }
}
