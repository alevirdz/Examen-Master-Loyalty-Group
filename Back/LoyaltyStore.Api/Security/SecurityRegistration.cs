using System.Text;
using LoyaltyStore.Business.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace LoyaltyStore.Api.Security;

public static class SecurityRegistration
{
    public static IServiceCollection AddSecurity(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtSettings = GetRequiredSettings<JwtSettings>(configuration, "Jwt");

        services.AddSingleton(jwtSettings);
        services.AddSingleton(GetRequiredSettings<AdministratorSettings>(configuration, "Administrator"));
        services.AddSingleton<IPasswordHasher, IdentityPasswordHasher>();
        services.AddSingleton<IAccessTokenGenerator, JwtAccessTokenGenerator>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = CreateValidationParameters(jwtSettings);
            });
        services.AddAuthorization();

        return services;
    }

    private static TokenValidationParameters CreateValidationParameters(JwtSettings settings)
    {
        return new TokenValidationParameters
        {
            ValidIssuer = settings.Issuer,
            ValidAudience = settings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SigningKey)),
            ValidateIssuerSigningKey = true,
            NameClaimType = JwtClaimNames.CustomerId,
            RoleClaimType = JwtClaimNames.Role
        };
    }

    private static TSettings GetRequiredSettings<TSettings>(IConfiguration configuration, string sectionName)
    {
        return configuration.GetSection(sectionName).Get<TSettings>()
            ?? throw new InvalidOperationException($"Configuration section {sectionName} is missing");
    }
}
