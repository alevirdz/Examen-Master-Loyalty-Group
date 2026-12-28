using System.ComponentModel.DataAnnotations;

namespace LoyaltyStore.Business.Articles;

public record ArticleRequest(
    [Required, StringLength(50)] string Code,
    [Required, StringLength(500)] string Description,
    [Range(0.01, 999999999)] decimal Price,
    [Range(0, int.MaxValue)] int Stock,
    [Required] IReadOnlyCollection<Guid> StoreIds);
