namespace Walletix.Wallet.Infrastructure.Persistence.Configurations;

public class ProcessedOperationConfiguration : IEntityTypeConfiguration<ProcessedOperation>
{
    public void Configure(EntityTypeBuilder<ProcessedOperation> builder)
    {
        builder.HasKey(x => new { x.WalletId, x.IdempotencyKey });
    }
}
