namespace Walletix.Wallet.Infrastructure.Messaging.Consumers;

public class UserRegisteredIntegrationEventConsumer(ISender sender) : IConsumer<UserRegisteredIntegrationEvent>
{
    public async Task Consume(ConsumeContext<UserRegisteredIntegrationEvent> context)
    {
        var message = context.Message;

        await sender.Send(new CreateWalletCommand(message.MessageId, message.UserId, message.FullName, message.Mobile), context.CancellationToken);
    }
}
