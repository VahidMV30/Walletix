namespace Walletix.Wallet.Application.Features.Wallet.Commands.UnfreezeWallet;

public record UnfreezeWalletCommand(Guid Id) : ICommand<ErrorOr<WalletResponse>>;
