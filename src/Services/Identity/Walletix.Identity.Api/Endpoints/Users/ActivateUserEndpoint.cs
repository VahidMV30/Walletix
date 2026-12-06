namespace Walletix.Identity.Api.Endpoints.Users;

public class ActivateUserEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/users/{userId:guid}/activate", async (Guid userId, ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new ActivateUserCommand(userId), cancellationToken);

                return result.Match(Results.Ok, errors => errors.ToProblem());
            })
            .RequireAuthorization(policy => policy.RequireRole(ApplicationRoles.Admin))
            .WithTags("Identity")
            .WithSummary("Activate a user. Auth: Required | Role: Admin");
    }
}
