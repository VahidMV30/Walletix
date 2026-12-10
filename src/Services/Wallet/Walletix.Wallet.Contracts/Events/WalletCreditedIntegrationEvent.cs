namespace Walletix.Wallet.Contracts.Events;

public record WalletCreditedIntegrationEvent(Guid MessageId, Guid WalletId, Guid UserId, decimal Amount, decimal NewBalance, Guid? TransferId, DateTime OccuredOn);
