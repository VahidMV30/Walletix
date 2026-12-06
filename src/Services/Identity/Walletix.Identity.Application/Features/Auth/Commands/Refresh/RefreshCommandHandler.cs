namespace Walletix.Identity.Application.Features.Auth.Commands.Refresh;

public class RefreshCommandHandler(
    ISecurityService securityService,
    IRefreshTokensRepository refreshTokensRepository,
    TimeProvider timeProvider,
    IUsersRepository usersRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<RefreshCommand, ErrorOr<AuthResponse>>
{
    public async Task<ErrorOr<AuthResponse>> Handle(RefreshCommand command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(command.RefreshToken)) return AuthErrors.InvalidRefreshToken;

        var tokenHash = securityService.HashRefreshToken(command.RefreshToken);

        var existingRefreshToken = await refreshTokensRepository.GetByTokenHashAsync(tokenHash, cancellationToken);

        var now = timeProvider.GetUtcNow().UtcDateTime;

        if (existingRefreshToken is null || existingRefreshToken.ExpiresAt <= now) return AuthErrors.InvalidRefreshToken;

        var user = await usersRepository.GetByIdWithRolesAsync(existingRefreshToken.UserId, cancellationToken);

        if (user is null) return AuthErrors.InvalidRefreshToken;

        if (!user.IsActive) return AuthErrors.AccountDeactivated;

        existingRefreshToken.RevokedAt = now;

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
