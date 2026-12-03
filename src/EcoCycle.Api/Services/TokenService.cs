using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using EcoCycle.Api.ViewModels;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace EcoCycle.Api.Services;

public sealed class TokenService(
    IOptions<JwtOptions> jwtOptions,
    IOptions<AuthOptions> authOptions,
    TimeProvider timeProvider) : ITokenService
{
    private readonly JwtOptions _jwt = jwtOptions.Value;
    private readonly AuthOptions _auth = authOptions.Value;

    public TokenResponse? CreateToken(string username, string password)
    {
        var user = _auth.Users.FirstOrDefault(x =>
            string.Equals(x.Username, username, StringComparison.OrdinalIgnoreCase));
        if (user is null || !FixedTimeEquals(user.Password, password))
        {
            return null;
        }

        var issuedAt = timeProvider.GetUtcNow();
        var expiresAt = issuedAt.AddMinutes(Math.Clamp(_jwt.ExpiresMinutes, 1, 1440));
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key)),
            SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            _jwt.Issuer,
            _jwt.Audience,
            claims,
            issuedAt.UtcDateTime,
            expiresAt.UtcDateTime,
            credentials);

        return new TokenResponse(new JwtSecurityTokenHandler().WriteToken(token), "Bearer", expiresAt.UtcDateTime, user.Role);
    }

    private static bool FixedTimeEquals(string configuredPassword, string suppliedPassword)
    {
        var expected = Encoding.UTF8.GetBytes(configuredPassword);
        var actual = Encoding.UTF8.GetBytes(suppliedPassword);
        return expected.Length == actual.Length && CryptographicOperations.FixedTimeEquals(expected, actual);
    }
}
