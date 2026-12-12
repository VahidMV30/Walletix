namespace Walletix.Transactions.Api.Endpoints.Transactions;

public class GetUserTransactionsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/transactions/user/{userId:guid}",
            async (Guid userId, [AsParameters] PaginatedRequest request, ISender sender, CancellationToken cancellationToken) =>
            {
                var query = new GetUserTransactionsQuery(userId, request.PageIndex, request.PageSize, request.Type);

                var result = await sender.Send(query, cancellationToken);

                return Results.Ok(result);
            })
            .RequireAuthorization(policy => policy.RequireRole(ApplicationRoles.Admin))
            .WithTags("Transactions")
            .WithSummary("Get user transactions. Auth: Required | Role: Admin");
    }
}
