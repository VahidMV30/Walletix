namespace Walletix.Wallet.Application.Interfaces.Repositories;

public interface IWalletsRepository : IBaseRepository<Guid, UserWallet>
{
    Task<PaginatedResponse<WalletResponse>> GetPaginatedAsync(int pageIndex, int pageSize, string? searchString, CancellationToken cancellationToken);
    Task<UserWallet?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);
}
