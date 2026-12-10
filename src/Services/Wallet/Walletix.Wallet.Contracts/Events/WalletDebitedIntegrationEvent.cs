namespace Walletix.Wallet.Contracts.Events;

public record WalletDebitedIntegrationEvent(Guid MessageId, Guid WalletId, Guid UserId, decimal Amount, decimal NewBalance, Guid? TransferId, DateTime OccuredOn);
