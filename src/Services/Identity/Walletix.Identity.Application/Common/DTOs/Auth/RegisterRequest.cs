namespace Walletix.Identity.Application.Common.DTOs.Auth;

public record RegisterRequest(string FullName, string Mobile, string Password, string ConfirmPassword);
