namespace Walletix.Identity.Application.Common.DTOs.Users;

public record UserResponse(Guid Id, string FullName, string Mobile, bool IsActive, List<string> Roles);
