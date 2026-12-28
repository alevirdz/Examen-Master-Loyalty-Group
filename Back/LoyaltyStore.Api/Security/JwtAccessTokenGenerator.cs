using System.Security.Claims;
using System.Text;
using LoyaltyStore.Business.Authentication;
using LoyaltyStore.Entities.Customers;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace LoyaltyStore.Api.Security;

public class JwtAccessTokenGenerator : IAccessTokenGenerator
{
    private readonly JwtSettings _settings;
    private readonly TimeProvider _timeProvider;

    public JwtAccessTokenGenerator(JwtSettings settings, TimeProvider timeProvider)
    {
        _settings = settings;
        _timeProvider = timeProvider;
    }

    public AccessToken GenerateToken(Customer customer)
    {
        var issuedAt = _timeProvider.GetUtcNow().UtcDateTime;
        var expiresAt = issuedAt.AddMinutes(_settings.ExpirationInMinutes);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Issuer = _settings.Issuer,
            Audience = _settings.Audience,
            IssuedAt = issuedAt,
            NotBefore = issuedAt,
            Expires = expiresAt,
            Subject = CreateIdentity(customer),
            SigningCredentials = CreateSigningCredentials()
        };

        return new AccessToken(new JsonWebTokenHandler().CreateToken(tokenDescriptor), expiresAt);
    }

    private static ClaimsIdentity CreateIdentity(Customer customer)
    {
        return new ClaimsIdentity(new[]
        {
            new Claim(JwtClaimNames.CustomerId, customer.Id.ToString()),
            new Claim(JwtClaimNames.Email, customer.Email),
            new Claim(JwtClaimNames.Role, customer.Role.ToString())
        });
    }

    private SigningCredentials CreateSigningCredentials()
    {
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SigningKey));

        return new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
    }
}
