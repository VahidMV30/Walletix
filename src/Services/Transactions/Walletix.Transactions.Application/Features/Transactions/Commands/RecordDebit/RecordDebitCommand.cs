namespace Walletix.Transactions.Application.Features.Transactions.Commands.RecordDebit;

public record RecordDebitCommand(Guid MessageId, Guid WalletId, Guid UserId, decimal Amount, decimal NewBalance, Guid? TransferId, DateTime OccurredOn) : ICommand<Unit>;
