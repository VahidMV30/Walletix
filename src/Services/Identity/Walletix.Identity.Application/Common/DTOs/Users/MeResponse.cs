namespace Walletix.Identity.Application.Common.DTOs.Users;

public record MeResponse(Guid Id, string FullName, string Mobile, List<string> Roles);
