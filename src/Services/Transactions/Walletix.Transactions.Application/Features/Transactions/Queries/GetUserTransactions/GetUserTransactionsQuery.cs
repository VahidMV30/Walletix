namespace Walletix.Transactions.Application.Features.Transactions.Queries.GetUserTransactions;

public record GetUserTransactionsQuery(Guid UserId, int PageIndex, int PageSize, TransactionType? Type) : IQuery<PaginatedResponse<TransactionResponse>>;
