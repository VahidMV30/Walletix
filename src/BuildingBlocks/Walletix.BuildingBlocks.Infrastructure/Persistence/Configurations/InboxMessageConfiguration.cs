namespace Walletix.BuildingBlocks.Infrastructure.Persistence.Configurations;

public class InboxMessageConfiguration : IEntityTypeConfiguration<InboxMessage>
{
    public void Configure(EntityTypeBuilder<InboxMessage> builder)
    {
        builder.HasKey(x => x.MessageId);

        builder.Property(x => x.Type).HasMaxLength(512).IsRequired();
    }
}
