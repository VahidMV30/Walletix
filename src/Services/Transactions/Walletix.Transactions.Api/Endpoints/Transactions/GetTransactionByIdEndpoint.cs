namespace Walletix.Transactions.Api.Endpoints.Transactions;

public class GetTransactionByIdEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/transactions/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetTransactionByIdQuery(id), cancellationToken);

            return result.Match(Results.Ok, errors => errors.ToProblem());
        })
            .RequireAuthorization()
            .WithTags("Transactions")
            .WithSummary("Get transaction by id. Auth: Required | Role: Any authenticated user");
    }
}
