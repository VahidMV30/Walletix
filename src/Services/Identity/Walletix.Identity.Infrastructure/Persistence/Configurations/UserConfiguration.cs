namespace Walletix.Identity.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasIndex(x => x.Mobile).IsUnique();

        builder.Property(x => x.FullName).HasMaxLength(128).IsRequired();
        builder.Property(x => x.Mobile).HasMaxLength(128).IsRequired();
        builder.Property(x => x.PasswordHash).HasMaxLength(256).IsRequired();

        builder.HasMany(x => x.UserRoles).WithOne(x => x.User).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(x => x.RefreshTokens).WithOne(x => x.User).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
