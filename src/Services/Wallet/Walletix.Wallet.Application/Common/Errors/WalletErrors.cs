namespace Walletix.Wallet.Application.Common.Errors;

public static class WalletErrors
{
    public static Error WalletNotFound => Error.NotFound("Wallet.NotFound", WalletMessages.WalletNotFound);
    public static Error WalletFrozen => Error.Validation("Wallet.Frozen", WalletMessages.WalletFrozen);
    public static Error InsufficientBalance => Error.Validation("Wallet.InsufficientBalance", WalletMessages.InsufficientBalance);
}
