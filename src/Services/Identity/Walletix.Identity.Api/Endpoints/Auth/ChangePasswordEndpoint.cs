namespace Walletix.Identity.Api.Endpoints.Auth;

public class ChangePasswordEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/auth/change-password",
            async (ChangePasswordRequest request, ISender sender, HttpContext httpContext, CancellationToken cancellationToken) =>
            {
                var command = new ChangePasswordCommand(request.CurrentPassword, request.NewPassword, request.ConfirmNewPassword);

                var result = await sender.Send(command, cancellationToken);

                return result.Match(
                    value =>
                    {
                        httpContext.Response.Cookies.Append("refresh-token", value.RefreshToken, new CookieOptions
                        {
                            HttpOnly = true,
                            Secure = true,
                            SameSite = SameSiteMode.Strict,
                            Expires = new DateTimeOffset(value.RefreshTokenExpiresAt, TimeSpan.Zero),
                            Path = "/api/auth"
                        });

                        return Results.Ok(new
                        {
                            value.AccessToken,
                            value.AccessTokenExpiresAt,
                            value.RefreshTokenExpiresAt
                        });
                    },
                    errors => errors.ToProblem());
            })
            .RequireAuthorization()
            .WithTags("Identity")
            .WithSummary("Change password. Auth: Required | Role: Any authenticated user");
    }
}
