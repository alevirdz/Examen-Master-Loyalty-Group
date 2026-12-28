using LoyaltyStore.Entities.Customers;

namespace LoyaltyStore.Business.Customers;

public record CustomerResponse(Guid Id, string FirstName, string LastName, string Address, string Email)
{
    public static CustomerResponse FromCustomer(Customer customer)
    {
        return new CustomerResponse(
            customer.Id,
            customer.FirstName,
            customer.LastName,
            customer.Address,
            customer.Email);
    }
}
