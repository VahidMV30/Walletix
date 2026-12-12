namespace Walletix.Transactions.Infrastructure.Persistence.Repositories;

public class TransactionsRepository(TransactionsDbContext dbContext) : BaseRepository<Guid, Transaction>(dbContext), ITransactionsRepository
{
    public async Task<PaginatedResponse<TransactionResponse>> GetPaginatedTransactionsAsync(Guid userId, int pageIndex, int pageSize, TransactionType? type,
        CancellationToken cancellationToken)
    {
        pageIndex = Math.Max(pageIndex, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var transactions = dbContext.Transactions.AsNoTracking().Where(x => x.UserId == userId);

        if (type != null) transactions = transactions.Where(x => x.Type == type);

        var totalCount = await transactions.CountAsync(cancellationToken);

        var items = await transactions
            .OrderByDescending(x => x.OccurredOn)
            .ThenBy(x => x.Id)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new TransactionResponse(
               x.Id,
               x.WalletId,
               x.UserId,
               x.Type,
               x.Amount,
               x.NewBalance,
               x.TransferId,
               x.OccurredOn))
            .ToListAsync(cancellationToken);

        return new PaginatedResponse<TransactionResponse>(items, pageIndex, pageSize, type, totalCount);
    }

    public async Task<TransactionResponse?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken)
    {
        return await dbContext.Transactions
            .AsNoTracking()
            .Where(x => x.Id == id && x.UserId == userId)
            .Select(x => new TransactionResponse(
                x.Id,
                x.WalletId,
                x.UserId,
                x.Type,
                x.Amount,
                x.NewBalance,
                x.TransferId,
                x.OccurredOn))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
