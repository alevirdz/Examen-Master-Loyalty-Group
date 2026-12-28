using LoyaltyStore.Business.Authentication;
using Microsoft.AspNetCore.Identity;

namespace LoyaltyStore.Api.Security;

public class IdentityPasswordHasher : IPasswordHasher
{
    private static readonly object PasswordOwner = new();

    private readonly PasswordHasher<object> _passwordHasher = new();

    public string HashPassword(string password)
    {
        return _passwordHasher.HashPassword(PasswordOwner, password);
    }

    public bool VerifyPassword(string passwordHash, string password)
    {
        var result = _passwordHasher.VerifyHashedPassword(PasswordOwner, passwordHash, password);

        return result != PasswordVerificationResult.Failed;
    }
}
