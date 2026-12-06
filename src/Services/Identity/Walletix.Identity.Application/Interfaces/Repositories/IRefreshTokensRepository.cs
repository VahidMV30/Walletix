namespace Walletix.Identity.Application.Interfaces.Repositories;

public interface IRefreshTokensRepository : IBaseRepository<Guid, RefreshToken>
{
    Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken);
    Task<List<RefreshToken>> GetActiveByUserIdAsync(Guid userId, CancellationToken cancellationToken);
}
