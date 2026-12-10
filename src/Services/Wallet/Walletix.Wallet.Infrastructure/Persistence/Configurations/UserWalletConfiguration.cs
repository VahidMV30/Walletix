namespace Walletix.Wallet.Infrastructure.Persistence.Configurations;

public class UserWalletConfiguration : IEntityTypeConfiguration<UserWallet>
{
    public void Configure(EntityTypeBuilder<UserWallet> builder)
    {
        builder.HasIndex(x => x.UserId).IsUnique();

        builder.Property(x => x.OwnerFullName).HasMaxLength(128).IsRequired();
        builder.Property(x => x.OwnerMobile).HasMaxLength(128).IsRequired();
        builder.Property(x => x.Balance).HasPrecision(18, 0);
        builder.Property(x => x.Version).IsConcurrencyToken();
    }
}
