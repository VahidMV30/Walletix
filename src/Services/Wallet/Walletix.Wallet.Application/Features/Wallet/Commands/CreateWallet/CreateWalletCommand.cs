namespace Walletix.Wallet.Application.Features.Wallet.Commands.CreateWallet;

public record CreateWalletCommand(Guid MessageId, Guid UserId, string OwnerFullName, string OwnerMobile) : ICommand<Unit>;
