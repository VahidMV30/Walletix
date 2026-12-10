namespace Walletix.Wallet.Application.Features.Wallet.Commands.Debit;

public record DebitCommand(Guid IdempotencyKey, decimal Amount) : ICommand<ErrorOr<WalletResponse>>;
