namespace Walletix.Wallet.Application.Features.Wallet.Commands.Credit;

public record CreditCommand(Guid IdempotencyKey, decimal Amount) : ICommand<ErrorOr<WalletResponse>>;
