namespace Walletix.Identity.Application.Features.Auth.Commands.Logout;

public class LogoutCommandHandler(
    ISecurityService securityService,
    IRefreshTokensRepository refreshTokensRepository,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork) : ICommandHandler<LogoutCommand, Unit>
{
    public async Task<Unit> Handle(LogoutCommand command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(command.RefreshToken)) return Unit.Value;

        var tokenHash = securityService.HashRefreshToken(command.RefreshToken);

        var existingRefreshToken = await refreshTokensRepository.GetByTokenHashAsync(tokenHash, cancellationToken);

        if (existingRefreshToken is null) return Unit.Value;

        var now = timeProvider.GetUtcNow().UtcDateTime;

        existingRefreshToken.RevokedAt = now;

        await unitOfWork.CommitChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
