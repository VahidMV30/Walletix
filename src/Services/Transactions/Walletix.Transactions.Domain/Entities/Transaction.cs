namespace Walletix.Transactions.Domain.Entities;

public class Transaction
{
    public Guid Id { get; set; }
    public Guid WalletId { get; set; }
    public Guid UserId { get; set; }
    public TransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public decimal NewBalance { get; set; }
    public Guid? TransferId { get; set; }
    public DateTime OccurredOn { get; set; }
    public DateTime CreatedAt { get; set; }
}
