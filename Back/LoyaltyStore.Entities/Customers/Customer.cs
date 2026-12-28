using LoyaltyStore.Entities.Common;

namespace LoyaltyStore.Entities.Customers;

public class Customer
{
    private Customer()
    {
    }

    public Customer(
        string firstName,
        string lastName,
        string address,
        string email,
        string passwordHash,
        CustomerRole role = CustomerRole.Customer)
    {
        Id = Guid.CreateVersion7();
        UpdateProfile(firstName, lastName, address);
        ChangeEmail(email);
        ChangePasswordHash(passwordHash);
        Role = role;
    }

    public Guid Id { get; private set; }

    public string FirstName { get; private set; } = string.Empty;

    public string LastName { get; private set; } = string.Empty;

    public string Address { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    public CustomerRole Role { get; private set; }

    public void UpdateProfile(string firstName, string lastName, string address)
    {
        FirstName = Guard.RequireText(firstName, nameof(FirstName));
        LastName = Guard.RequireText(lastName, nameof(LastName));
        Address = Guard.RequireText(address, nameof(Address));
    }

    public void ChangeEmail(string email)
    {
        Email = Guard.RequireText(email, nameof(Email)).ToLowerInvariant();
    }

    public void ChangePasswordHash(string passwordHash)
    {
        PasswordHash = Guard.RequireText(passwordHash, nameof(PasswordHash));
    }
}
