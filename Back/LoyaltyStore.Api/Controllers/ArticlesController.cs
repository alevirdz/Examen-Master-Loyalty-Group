using LoyaltyStore.Business.Articles;
using LoyaltyStore.Entities.Customers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoyaltyStore.Api.Controllers;

public class ArticlesController : CrudController<ArticleRequest, ArticleRequest, ArticleResponse>
{
    private const int MaximumImageSizeInBytes = 5 * 1024 * 1024;

    private static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

    private readonly IArticleService _articleService;

    public ArticlesController(IArticleService articleService) : base(articleService)
    {
        _articleService = articleService;
    }

    [Authorize(Roles = nameof(CustomerRole.Administrator))]
    [HttpPut("{id:guid}/image")]
    public async Task<ActionResult<ArticleResponse>> ChangeImage(
        Guid id,
        IFormFile image,
        CancellationToken cancellationToken)
    {
        var fileExtension = Path.GetExtension(image.FileName).ToLowerInvariant();

        if (!AllowedImageExtensions.Contains(fileExtension))
        {
            return Problem(title: "La imagen debe ser JPG, PNG o WEBP", statusCode: StatusCodes.Status400BadRequest);
        }

        if (image.Length is 0 or > MaximumImageSizeInBytes)
        {
            return Problem(title: "La imagen debe pesar menos de 5 MB", statusCode: StatusCodes.Status400BadRequest);
        }

        await using var content = image.OpenReadStream();

        return await _articleService.ChangeImageAsync(id, content, fileExtension, cancellationToken);
    }
}
