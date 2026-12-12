namespace Walletix.Transactions.Application.Interfaces.Repositories;

public interface ITransactionsRepository : IBaseRepository<Guid, Transaction>
{
    Task<PaginatedResponse<TransactionResponse>> GetPaginatedTransactionsAsync(
        Guid userId, int pageIndex, int pageSize, TransactionType? type, CancellationToken cancellationToken);

    Task<TransactionResponse?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken);
}
