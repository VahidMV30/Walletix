namespace Walletix.Wallet.Api.Endpoints.Wallets;

public class GetPaginatedWalletsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/wallets", async ([AsParameters] PaginatedRequest request, ISender sender, CancellationToken cancellationToken) =>
        {
            var query = new GetPaginatedWalletsQuery(request.PageIndex, request.PageSize, request.SearchString);

            var result = await sender.Send(query, cancellationToken);

            return Results.Ok(result);
        })
        .RequireAuthorization(policy => policy.RequireRole(ApplicationRoles.Admin))
        .WithTags("Wallet")
        .WithSummary("Get paginated wallets. Auth: Required | Role: Admin");
    }
}
