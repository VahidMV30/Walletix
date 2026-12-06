namespace Walletix.Identity.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler(
    IUsersRepository usersRepository,
    TimeProvider timeProvider,
    ISecurityService securityService,
    IRefreshTokensRepository refreshTokensRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<LoginCommand, ErrorOr<AuthResponse>>
{
    public async Task<ErrorOr<AuthResponse>> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        command = command with { Mobile = command.Mobile.Trim() };

        var user = await usersRepository.GetByMobileWithRolesAsync(command.Mobile, cancellationToken);

        if (user is null || !securityService.VerifyPassword(user.PasswordHash, command.Password)) return AuthErrors.InvalidCredentials;

        if (!user.IsActive) return AuthErrors.AccountDeactivated;

        var now = timeProvider.GetUtcNow().UtcDateTime;

        var accessToken = securityService.GenerateAccessToken(user.Id, user.FullName, user.Mobile, user.UserRoles.Select(x => x.Role.Name).ToList());

        var refreshTokenExpiresAt = now.Add(securityService.RefreshTokenLifetime);

        var (refreshToken, hashedRefreshToken) = securityService.GenerateRefreshToken();

        var newRefreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = hashedRefreshToken,
            ExpiresAt = refreshTokenExpiresAt
        };

        await refreshTokensRepository.CreateAsync(newRefreshToken, cancellationToken);

        await unitOfWork.CommitChangesAsync(cancellationToken);

        return new AuthResponse(accessToken, now.Add(securityService.AccessTokenLifetime), refreshToken, refreshTokenExpiresAt);
    }
}
