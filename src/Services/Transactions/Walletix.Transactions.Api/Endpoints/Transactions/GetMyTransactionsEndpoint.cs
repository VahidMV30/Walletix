namespace Walletix.Transactions.Api.Endpoints.Transactions;

public class GetMyTransactionsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/transactions/me", async ([AsParameters] PaginatedRequest request, ISender sender, CancellationToken cancellationToken) =>
            {
                var query = new GetMyTransactionsQuery(request.PageIndex, request.PageSize, request.Type);

                var result = await sender.Send(query, cancellationToken);

                return Results.Ok(result);
            })
            .RequireAuthorization()
            .WithTags("Transactions")
            .WithSummary("Get my transactions. Auth: Required | Role: Any authenticated user");
    }
}
