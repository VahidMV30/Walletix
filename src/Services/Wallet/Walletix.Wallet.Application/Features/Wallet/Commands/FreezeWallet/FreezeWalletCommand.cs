namespace Walletix.Wallet.Application.Features.Wallet.Commands.FreezeWallet;

public record FreezeWalletCommand(Guid Id) : ICommand<ErrorOr<WalletResponse>>;
