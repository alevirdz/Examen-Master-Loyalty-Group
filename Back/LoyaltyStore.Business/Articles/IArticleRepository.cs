using LoyaltyStore.Business.Common;
using LoyaltyStore.Entities.Articles;

namespace LoyaltyStore.Business.Articles;

public interface IArticleRepository : IRepository<Article>
{
    Task<bool> IsCodeUsedByAnotherArticleAsync(string code, Guid articleId, CancellationToken cancellationToken);

    Task<bool> HasPurchasesAsync(Guid articleId, CancellationToken cancellationToken);
}
