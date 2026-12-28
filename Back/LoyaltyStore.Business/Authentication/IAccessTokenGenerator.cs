using LoyaltyStore.Entities.Customers;

namespace LoyaltyStore.Business.Authentication;

public interface IAccessTokenGenerator
{
    AccessToken GenerateToken(Customer customer);
}
