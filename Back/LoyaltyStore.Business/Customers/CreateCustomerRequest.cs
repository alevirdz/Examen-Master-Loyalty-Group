using System.ComponentModel.DataAnnotations;

namespace LoyaltyStore.Business.Customers;

public record CreateCustomerRequest(
    [Required, StringLength(100)] string FirstName,
    [Required, StringLength(150)] string LastName,
    [Required, StringLength(300)] string Address,
    [Required, EmailAddress, StringLength(256)] string Email,
    [Required, StringLength(100, MinimumLength = 8)] string Password);
