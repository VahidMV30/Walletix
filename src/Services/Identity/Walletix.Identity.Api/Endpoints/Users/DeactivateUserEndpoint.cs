namespace Walletix.Identity.Api.Endpoints.Users;

public class DeactivateUserEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/users/{userId:guid}/deactivate", async (Guid userId, ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new DeactivateUserCommand(userId), cancellationToken);

                return result.Match(Results.Ok, errors => errors.ToProblem());
            })
            .RequireAuthorization(policy => policy.RequireRole(ApplicationRoles.Admin))
            .WithTags("Identity")
            .WithSummary("Deactivate a user. Auth: Required | Role: Admin");
    }
}
