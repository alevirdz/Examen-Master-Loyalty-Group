using LoyaltyStore.Business.Common;

namespace LoyaltyStore.Business.Articles;

public interface IArticleService : ICrudService<ArticleRequest, ArticleRequest, ArticleResponse>
{
    Task<ArticleResponse> ChangeImageAsync(
        Guid id,
        Stream content,
        string fileExtension,
        CancellationToken cancellationToken);
}
