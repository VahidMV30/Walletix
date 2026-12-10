namespace Walletix.Wallet.Domain.Entities;

public class UserWallet
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string OwnerFullName { get; set; } = string.Empty;
    public string OwnerMobile { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public WalletStatus Status { get; set; }
    public int Version { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
