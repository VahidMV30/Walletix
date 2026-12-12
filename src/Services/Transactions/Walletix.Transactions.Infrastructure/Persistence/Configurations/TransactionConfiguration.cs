namespace Walletix.Transactions.Infrastructure.Persistence.Configurations;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.HasIndex(x => x.TransferId);
        builder.HasIndex(x => new { x.UserId, x.OccurredOn });

        builder.Property(x => x.Amount).HasPrecision(18, 0);
        builder.Property(x => x.NewBalance).HasPrecision(18, 0);
    }
}
