namespace Walletix.Wallet.Api.Endpoints.Wallets;

public class CreditEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/wallets/credit",
            async (CreditRequest request, [FromHeader(Name = "Idempotency-Key")] Guid idempotencyKey, ISender sender, CancellationToken cancellationToken) =>
            {
                var command = new CreditCommand(idempotencyKey, request.Amount);

                var result = await sender.Send(command, cancellationToken);

                return result.Match(Results.Ok, errors => errors.ToProblem());
            })
            .RequireAuthorization()
            .WithTags("Wallet")
            .WithSummary("Credit wallet. Auth: Required | Role: any authenticated user");
    }
}
