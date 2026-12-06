namespace Walletix.Identity.Application.Features.Auth.Commands.ChangePassword;

public class ChangePasswordCommandHandler(
    IUsersRepository usersRepository,
    ICurrentUser currentUser,
    ISecurityService securityService,
    TimeProvider timeProvider,
    IRefreshTokensRepository refreshTokensRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<ChangePasswordCommand, ErrorOr<AuthResponse>>
{
    public async Task<ErrorOr<AuthResponse>> Handle(ChangePasswordCommand command, CancellationToken cancellationToken)
    {
        var user = await usersRepository.GetByIdWithRolesAsync(currentUser.Id, cancellationToken);

        if (user is null) return AuthErrors.AccountNotFound;

        if (!user.IsActive) return AuthErrors.AccountDeactivated;

        if (!securityService.VerifyPassword(user.PasswordHash, command.CurrentPassword)) return AuthErrors.IncorrectCurrentPassword;

        var now = timeProvider.GetUtcNow().UtcDateTime;

        user.PasswordHash = securityService.HashPassword(command.NewPassword);

        var activeRefreshTokens = await refreshTokensRepository.GetActiveByUserIdAsync(user.Id, cancellationToken);

        foreach (var activeRefreshToken in activeRefreshTokens) activeRefreshToken.RevokedAt = now;

        var newAccessToken = securityService.GenerateAccessToken(user.Id, user.FullName, user.Mobile, user.UserRoles.Select(x => x.Role.Name).ToList());

        var (refreshToken, hashedRefreshToken) = securityService.GenerateRefreshToken();
        var refreshTokenExpiresAt = now.Add(securityService.RefreshTokenLifetime);

        await refreshTokensRepository.CreateAsync(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = hashedRefreshToken,
            ExpiresAt = refreshTokenExpiresAt
        }, cancellationToken);

        await unitOfWork.CommitChangesAsync(cancellationToken);

        return new AuthResponse(newAccessToken, now.Add(securityService.AccessTokenLifetime), refreshToken, refreshTokenExpiresAt);
    }
}
