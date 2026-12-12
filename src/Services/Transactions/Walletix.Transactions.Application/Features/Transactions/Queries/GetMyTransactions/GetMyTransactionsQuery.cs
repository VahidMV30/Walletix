namespace Walletix.Transactions.Application.Features.Transactions.Queries.GetMyTransactions;

public record GetMyTransactionsQuery(int PageIndex, int PageSize, TransactionType? Type) : IQuery<PaginatedResponse<TransactionResponse>>;
