namespace Walletix.Identity.Infrastructure.Services;

public class SecurityService(TimeProvider timeProvider, IConfiguration configuration) : ISecurityService
{
    private readonly PasswordHasher<object> _hasher = new();
    public TimeSpan AccessTokenLifetime => TimeSpan.FromMinutes(configuration.GetValue<int>("AuthSettings:Jwt:AccessTokenExpiryInMinutes"));
    public TimeSpan RefreshTokenLifetime => TimeSpan.FromDays(configuration.GetValue<int>("AuthSettings:Jwt:RefreshTokenExpiryInDays"));

    public string HashPassword(string password)
    {
        return _hasher.HashPassword(null!, password);
    }

    public bool VerifyPassword(string hashedPassword, string providedPassword)
    {
        var result = _hasher.VerifyHashedPassword(null!, hashedPassword, providedPassword);
        return result != PasswordVerificationResult.Failed;
    }

    public string GenerateAccessToken(Guid userId, string fullName, string mobile, List<string> roles)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;

        var claims = new List<Claim>
        {
            new ("sub", userId.ToString()),
            new ("jti", Guid.NewGuid().ToString()),
            new ("fullName", fullName),
            new ("mobile", mobile)
        };

        claims.AddRange(roles.Select(x => new Claim(ClaimTypes.Role, x)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration.GetValue<string>("AuthSettings:Jwt:SecretKey")!));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = configuration.GetValue<string>("AuthSettings:Jwt:Issuer"),
            Audience = configuration.GetValue<string>("AuthSettings:Jwt:Audience"),
            IssuedAt = now,
            NotBefore = now,
            Expires = now.Add(AccessTokenLifetime),
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }

    public (string refreshToken, string hashedRefreshToken) GenerateRefreshToken()
    {
        var refreshToken = Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(64));

        return (refreshToken, HashRefreshToken(refreshToken));
    }

    public string HashRefreshToken(string refreshToken)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken));

        return Convert.ToHexString(bytes);
    }
}
