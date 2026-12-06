namespace Walletix.Identity.Api.Endpoints.Users;

public class MeEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/users/me", async (ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new MeQuery(), cancellationToken);

            return result.Match(Results.Ok, errors => errors.ToProblem());
        })
        .RequireAuthorization()
        .WithTags("Identity")
        .WithSummary("Get current user's profile. Auth: Required | Roles: Any authenticated user");
    }
}
