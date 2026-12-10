namespace Walletix.Wallet.Infrastructure.Persistence.Repositories;

public class WalletsRepository(WalletDbContext dbContext) : BaseRepository<Guid, UserWallet>(dbContext), IWalletsRepository
{
    public async Task<PaginatedResponse<WalletResponse>> GetPaginatedAsync(int pageIndex, int pageSize, string? searchString, CancellationToken cancellationToken)
    {
        pageIndex = Math.Max(pageIndex, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var wallets = dbContext.Wallets.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            var search = searchString.Trim();
            wallets = wallets.Where(x => x.OwnerFullName.Contains(search) || x.OwnerMobile.Contains(search));
        }

        var totalCount = await wallets.CountAsync(cancellationToken);

        var items = await wallets
            .OrderBy(x => x.OwnerFullName)
            .ThenBy(x => x.OwnerMobile)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new WalletResponse(
                x.Id,
                x.UserId,
                x.OwnerFullName,
                x.OwnerMobile,
                x.Balance,
                x.Status,
                x.Version))
            .ToListAsync(cancellationToken);

        return new PaginatedResponse<WalletResponse>(items, pageIndex, pageSize, searchString ?? "", totalCount);
    }

    public async Task<UserWallet?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await dbContext.Wallets.FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);
    }
}
