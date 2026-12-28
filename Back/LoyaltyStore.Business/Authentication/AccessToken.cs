namespace LoyaltyStore.Business.Authentication;

public record AccessToken(string Value, DateTime ExpiresAt);
