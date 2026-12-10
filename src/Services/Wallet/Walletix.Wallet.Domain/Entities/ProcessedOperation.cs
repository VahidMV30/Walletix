namespace Walletix.Wallet.Domain.Entities;

public class ProcessedOperation
{
    public Guid WalletId { get; set; }
    public Guid IdempotencyKey { get; set; }
    public DateTime CreatedAt { get; set; }
}
