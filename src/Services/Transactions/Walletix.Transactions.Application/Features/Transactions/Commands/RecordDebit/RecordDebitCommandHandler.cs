namespace Walletix.Transactions.Application.Features.Transactions.Commands.RecordDebit;

public class RecordDebitCommandHandler(
    IInboxStore inboxStore,
    ITransactionsRepository transactionsRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<RecordDebitCommand, Unit>
{
    public async Task<Unit> Handle(RecordDebitCommand command, CancellationToken cancellationToken)
    {
        if (await inboxStore.ExistsAsync(command.MessageId, cancellationToken)) return Unit.Value;

        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            WalletId = command.WalletId,
            UserId = command.UserId,
            Type = TransactionType.Debit,
            Amount = command.Amount,
            NewBalance = command.NewBalance,
            TransferId = command.TransferId,
            OccurredOn = command.OccurredOn
        };

        await transactionsRepository.CreateAsync(transaction, cancellationToken);

        await inboxStore.AddAsync(command.MessageId, nameof(WalletCreditedIntegrationEvent), cancellationToken);

        await unitOfWork.CommitChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
