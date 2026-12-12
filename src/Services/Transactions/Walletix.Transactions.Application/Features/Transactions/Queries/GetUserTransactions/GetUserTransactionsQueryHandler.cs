namespace Walletix.Transactions.Application.Features.Transactions.Queries.GetUserTransactions;

public class GetUserTransactionsQueryHandler(
    ITransactionsRepository transactionsRepository) : IQueryHandler<GetUserTransactionsQuery, PaginatedResponse<TransactionResponse>>
{
    public async Task<PaginatedResponse<TransactionResponse>> Handle(GetUserTransactionsQuery query, CancellationToken cancellationToken)
    {
        return await transactionsRepository.GetPaginatedTransactionsAsync(query.UserId, query.PageIndex, query.PageSize, query.Type, cancellationToken);
    }
}
