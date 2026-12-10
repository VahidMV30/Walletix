namespace Walletix.Wallet.Api.Endpoints.Wallets;

public class DebitEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("api/wallets/debit",
            async (DebitRequest request, [FromHeader(Name = "Idempotency-Key")] Guid idempotencyKey, ISender sender, CancellationToken cancellationToken) =>
            {
                var command = new DebitCommand(idempotencyKey, request.Amount);

                var result = await sender.Send(command, cancellationToken);

                return result.Match(Results.Ok, errors => errors.ToProblem());
            })
            .RequireAuthorization()
            .WithTags("Wallet")
            .WithSummary("Debit wallet. Auth: Required | Role: any authenticated user"); ;
    }
}
