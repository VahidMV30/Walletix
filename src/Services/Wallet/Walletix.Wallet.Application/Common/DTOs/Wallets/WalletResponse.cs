namespace Walletix.Wallet.Application.Common.DTOs.Wallets;

public record WalletResponse(Guid Id, Guid UserId, string OwnerFullName, string OwnerMobile, decimal Balance, WalletStatus Status, int Version);
