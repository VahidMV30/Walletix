namespace Walletix.Transactions.Application.Features.Transactions.Queries.GetTransactionById;

public record GetTransactionByIdQuery(Guid Id) : IQuery<ErrorOr<TransactionResponse>>;
