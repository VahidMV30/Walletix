namespace Walletix.Transactions.Infrastructure.Messaging.Consumers;

public class WalletDebitedIntegrationEventConsumer(ISender sender) : IConsumer<WalletDebitedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<WalletDebitedIntegrationEvent> context)
    {
        var message = context.Message;

        await sender.Send(new RecordDebitCommand(
            message.MessageId,
            message.WalletId,
            message.UserId,
            message.Amount,
            message.NewBalance,
            message.TransferId,
            message.OccuredOn), context.CancellationToken);
    }
}
