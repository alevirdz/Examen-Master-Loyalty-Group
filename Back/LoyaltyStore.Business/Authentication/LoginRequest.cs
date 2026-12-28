using System.ComponentModel.DataAnnotations;

namespace LoyaltyStore.Business.Authentication;

public record LoginRequest(
    [Required, EmailAddress, StringLength(256)] string Email,
    [Required, StringLength(100)] string Password);
