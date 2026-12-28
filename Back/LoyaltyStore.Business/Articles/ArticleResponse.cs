using LoyaltyStore.Entities.Articles;

namespace LoyaltyStore.Business.Articles;

public record ArticleResponse(
    Guid Id,
    string Code,
    string Description,
    decimal Price,
    int Stock,
    string? ImagePath,
    IReadOnlyList<ArticleStoreResponse> Stores)
{
    public static ArticleResponse FromArticle(Article article)
    {
        var stores = article.ArticleStores
            .Select(articleStore => new ArticleStoreResponse(articleStore.StoreId, articleStore.AssignedAt))
            .ToList();

        return new ArticleResponse(
            article.Id,
            article.Code,
            article.Description,
            article.Price,
            article.Stock,
            article.ImagePath,
            stores);
    }
}

public record ArticleStoreResponse(Guid StoreId, DateTime AssignedAt);
