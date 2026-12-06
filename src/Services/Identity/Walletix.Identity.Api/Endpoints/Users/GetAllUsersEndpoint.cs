namespace Walletix.Identity.Api.Endpoints.Users;

public class GetAllUsersEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/users", async ([AsParameters] PaginatedRequest request, ISender sender, CancellationToken cancellationToken) =>
        {
            var query = new GetPaginatedUsersQuery(request.PageIndex, request.PageSize, request.SearchString);

            var result = await sender.Send(query, cancellationToken);

            return Results.Ok(result);
        })
        .RequireAuthorization(policy => policy.RequireRole(ApplicationRoles.Admin))
        .WithTags("Identity")
        .WithSummary("Get paginated users. Auth: Required | Roles: Admin");
    }
}
