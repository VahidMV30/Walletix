namespace Walletix.Wallet.Api.Endpoints.Wallets;

public class UnfreezeWalletEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/wallets/{id:guid}/unfreeze", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new UnfreezeWalletCommand(id), cancellationToken);

            return result.Match(Results.Ok, errors => errors.ToProblem());
        })
        .RequireAuthorization(policy => policy.RequireRole(ApplicationRoles.Admin))
        .WithTags("Identity")
        .WithSummary("Unfreeze a wallet. Auth:Required | Role: Admin");
    }
}
