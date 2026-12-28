using LoyaltyStore.Entities.Customers;

namespace LoyaltyStore.Business.Authentication;

public record AuthenticationResponse(
    string Token,
    DateTime ExpiresAt,
    Guid CustomerId,
    string FirstName,
    string Role)
{
    public static AuthenticationResponse FromCustomer(Customer customer, AccessToken accessToken)
    {
        return new AuthenticationResponse(
            accessToken.Value,
            accessToken.ExpiresAt,
            customer.Id,
            customer.FirstName,
            customer.Role.ToString());
    }
}
