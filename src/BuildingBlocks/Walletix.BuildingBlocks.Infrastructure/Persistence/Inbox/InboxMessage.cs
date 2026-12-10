namespace Walletix.BuildingBlocks.Infrastructure.Persistence.Inbox;

public class InboxMessage
{
    public Guid MessageId { get; set; }
    public string Type { get; set; } = string.Empty;
    public DateTime ProcessedAt { get; set; }
}
