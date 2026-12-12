namespace Walletix.Transactions.Application.Features.Transactions.Commands.RecordCredit;

public class RecordCreditCommandHandler(
    IInboxStore inboxStore,
    ITransactionsRepository transactionsRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<RecordCreditCommand, Unit>
{
    public async Task<Unit> Handle(RecordCreditCommand command, CancellationToken cancellationToken)
    {
        if (await inboxStore.ExistsAsync(command.MessageId, cancellationToken)) return Unit.Value;

        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            WalletId = command.WalletId,
            UserId = command.UserId,
            Type = TransactionType.Credit,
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
