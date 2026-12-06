namespace Walletix.Identity.Application.Interfaces.Services;

public interface ISecurityService
{
    TimeSpan AccessTokenLifetime { get; }
    TimeSpan RefreshTokenLifetime { get; }

    string HashPassword(string password);
    bool VerifyPassword(string hashedPassword, string providedPassword);
    string GenerateAccessToken(Guid userId, string fullName, string mobile, List<string> roles);
    (string refreshToken, string hashedRefreshToken) GenerateRefreshToken();
    string HashRefreshToken(string refreshToken);
}
