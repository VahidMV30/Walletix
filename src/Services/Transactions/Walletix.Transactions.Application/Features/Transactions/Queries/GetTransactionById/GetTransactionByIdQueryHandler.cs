namespace Walletix.Transactions.Application.Features.Transactions.Queries.GetTransactionById;

public class GetTransactionByIdQueryHandler(
    ITransactionsRepository transactionsRepository,
    ICurrentUser currentUser) : IQueryHandler<GetTransactionByIdQuery, ErrorOr<TransactionResponse>>
{
    public async Task<ErrorOr<TransactionResponse>> Handle(GetTransactionByIdQuery query, CancellationToken cancellationToken)
    {
        var transaction = await transactionsRepository.GetByIdAsync(query.Id, currentUser.Id, cancellationToken);

        if (transaction is null) return TransactionErrors.NotFound;

        return transaction;
    }
}
