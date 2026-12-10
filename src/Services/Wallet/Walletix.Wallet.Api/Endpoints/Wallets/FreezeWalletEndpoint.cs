namespace Walletix.Wallet.Api.Endpoints.Wallets;

public class FreezeWalletEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/wallets/{id:guid}/freeze", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new FreezeWalletCommand(id), cancellationToken);

            return result.Match(Results.Ok, errors => errors.ToProblem());
        })
        .RequireAuthorization(policy => policy.RequireRole(ApplicationRoles.Admin))
        .WithTags("Wallet")
        .WithSummary("Freeze a wallet. Auth: Required | Role: Admin")
        .WithDescription("A frozen wallet cannot be credited or debited.");
    }
}
