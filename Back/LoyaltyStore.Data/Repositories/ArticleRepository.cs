using LoyaltyStore.Business.Articles;
using LoyaltyStore.Entities.Articles;
using Microsoft.EntityFrameworkCore;

namespace LoyaltyStore.Data.Repositories;

public class ArticleRepository : Repository<Article>, IArticleRepository
{
    public ArticleRepository(LoyaltyStoreDbContext context) : base(context)
    {
    }

    public override async Task<IReadOnlyList<Article>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await Context.Articles
            .AsNoTracking()
            .Include(article => article.ArticleStores)
            .ToListAsync(cancellationToken);
    }

    public override async Task<Article?> FindByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await Context.Articles
            .Include(article => article.ArticleStores)
            .FirstOrDefaultAsync(article => article.Id == id, cancellationToken);
    }

    public Task<bool> IsCodeUsedByAnotherArticleAsync(string code, Guid articleId, CancellationToken cancellationToken)
    {
        return Context.Articles.AnyAsync(
            article => article.Code == code && article.Id != articleId,
            cancellationToken);
    }

    public Task<bool> HasPurchasesAsync(Guid articleId, CancellationToken cancellationToken)
    {
        return Context.CustomerArticles.AnyAsync(
            customerArticle => customerArticle.ArticleId == articleId,
            cancellationToken);
    }
}
