namespace Walletix.Identity.Contracts.Events;

public record UserRegisteredIntegrationEvent(Guid UserId, string FullName, string Mobile);
