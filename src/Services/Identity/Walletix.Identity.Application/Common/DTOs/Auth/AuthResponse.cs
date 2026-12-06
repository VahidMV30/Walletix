namespace Walletix.Identity.Application.Common.DTOs.Auth;

public record AuthResponse(string AccessToken, DateTime AccessTokenExpiresAt, string RefreshToken, DateTime RefreshTokenExpiresAt);
