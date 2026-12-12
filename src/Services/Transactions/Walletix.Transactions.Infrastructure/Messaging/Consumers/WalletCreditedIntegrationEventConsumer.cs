namespace Walletix.Transactions.Infrastructure.Messaging.Consumers;

public class WalletCreditedIntegrationEventConsumer(ISender sender) : IConsumer<WalletCreditedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<WalletCreditedIntegrationEvent> context)
    {
        var message = context.Message;

        await sender.Send(new RecordCreditCommand(
            message.MessageId,
            message.WalletId,
            message.UserId,
            message.Amount,
            message.NewBalance,
            message.TransferId,
            message.OccuredOn), context.CancellationToken);
    }
}
