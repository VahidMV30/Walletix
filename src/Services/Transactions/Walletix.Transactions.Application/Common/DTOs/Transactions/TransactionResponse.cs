namespace Walletix.Transactions.Application.Common.DTOs.Transactions;

public record TransactionResponse(
    Guid Id,
    Guid WalletId,
    Guid UserId,
    TransactionType Type,
    decimal Amount,
    decimal NewBalance,
    Guid? TransferId,
    DateTime OccurredOn);
