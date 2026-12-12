namespace Walletix.Transactions.Application.Features.Transactions.Queries.GetMyTransactions;

public class GetMyTransactionsQueryHandler(
    ITransactionsRepository transactionsRepository,
    ICurrentUser currentUser) : IQueryHandler<GetMyTransactionsQuery, PaginatedResponse<TransactionResponse>>
{
    public async Task<PaginatedResponse<TransactionResponse>> Handle(GetMyTransactionsQuery query, CancellationToken cancellationToken)
    {
        return await transactionsRepository.GetPaginatedTransactionsAsync(currentUser.Id, query.PageIndex, query.PageSize, query.Type, cancellationToken);
    }
}
