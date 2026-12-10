namespace Walletix.Identity.Application.Features.Auth.Commands.Register;

public class RegisterCommandHandler(
    IUsersRepository usersRepository,
    IRolesRepository rolesRepository,
    ISecurityService securityService,
    TimeProvider timeProvider,
    IRefreshTokensRepository refreshTokensRepository,
    IOutboxWriter outboxWriter,
    IUnitOfWork unitOfWork) : ICommandHandler<RegisterCommand, ErrorOr<AuthResponse>>
{
    public async Task<ErrorOr<AuthResponse>> Handle(RegisterCommand command, CancellationToken cancellationToken)
    {
        command = command with { FullName = command.FullName.Trim(), Mobile = command.Mobile.Trim() };

        var existingUser = await usersRepository.GetByMobileAsync(command.Mobile, cancellationToken);

        if (existingUser is not null) return AuthErrors.AlreadyRegistered;

        var userRole = await rolesRepository.GetByNameAsync(ApplicationRoles.User, cancellationToken);

        var newUser = new User
        {
            Id = Guid.NewGuid(),
            FullName = command.FullName,
            Mobile = command.Mobile,
            PasswordHash = securityService.HashPassword(command.Password),
            UserRoles = [new UserRole { RoleId = userRole!.Id }]
        };

        var now = timeProvider.GetUtcNow().UtcDateTime;

        var accessToken = securityService.GenerateAccessToken(newUser.Id, newUser.FullName, newUser.Mobile, [userRole!.Name]);

        var (refreshToken, hashedRefreshToken) = securityService.GenerateRefreshToken();
        var refreshTokenExpiresAt = now.Add(securityService.RefreshTokenLifetime);

        var newRefreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = newUser.Id,
            TokenHash = hashedRefreshToken,
            ExpiresAt = refreshTokenExpiresAt
        };

        await usersRepository.CreateAsync(newUser, cancellationToken);

        await refreshTokensRepository.CreateAsync(newRefreshToken, cancellationToken);

        var userRegisteredIntegrationEvent = new UserRegisteredIntegrationEvent(Guid.NewGuid(), newUser.Id, newUser.FullName, newUser.Mobile);

        await outboxWriter.WriteAsync(userRegisteredIntegrationEvent, cancellationToken);

        await unitOfWork.CommitChangesAsync(cancellationToken);

        return new AuthResponse(accessToken, now.Add(securityService.AccessTokenLifetime), refreshToken, refreshTokenExpiresAt);
    }
}
