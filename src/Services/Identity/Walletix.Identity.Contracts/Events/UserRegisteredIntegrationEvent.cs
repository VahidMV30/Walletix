namespace Walletix.Identity.Contracts.Events;

public record UserRegisteredIntegrationEvent(Guid MessageId, Guid UserId, string FullName, string Mobile);
