using System.ComponentModel.DataAnnotations;

namespace LoyaltyStore.Business.Stores;

public record StoreRequest(
    [Required, StringLength(150)] string BranchName,
    [Required, StringLength(300)] string Address);
