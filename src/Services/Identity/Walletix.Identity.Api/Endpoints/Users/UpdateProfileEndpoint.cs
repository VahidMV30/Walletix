namespace Walletix.Identity.Api.Endpoints.Users;

public class UpdateProfileEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/users/me", async (UpdateProfileRequest request, ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new UpdateProfileCommand(request.FullName), cancellationToken);
                return result.Match(Results.Ok, errors => errors.ToProblem());
            })
            .RequireAuthorization()
            .WithTags("Identity")
            .WithSummary("Update user's profile. Auth: Required | Role: Any authenticated user");
    }
}
