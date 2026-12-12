namespace Walletix.Transactions.Application.Features.Transactions.Commands.RecordCredit;

public record RecordCreditCommand(Guid MessageId, Guid WalletId, Guid UserId, decimal Amount, decimal NewBalance, Guid? TransferId, DateTime OccurredOn) : ICommand<Unit>;
