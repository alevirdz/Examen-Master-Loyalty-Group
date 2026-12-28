using LoyaltyStore.Business.Customers;
using LoyaltyStore.Entities.Customers;
using Microsoft.EntityFrameworkCore;

namespace LoyaltyStore.Data.Repositories;

public class CustomerRepository : Repository<Customer>, ICustomerRepository
{
    public CustomerRepository(LoyaltyStoreDbContext context) : base(context)
    {
    }

    public Task<Customer?> FindByEmailAsync(string email, CancellationToken cancellationToken)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();

        return Context.Customers.FirstOrDefaultAsync(
            customer => customer.Email == normalizedEmail,
            cancellationToken);
    }

    public Task<bool> IsEmailUsedByAnotherCustomerAsync(
        string email,
        Guid customerId,
        CancellationToken cancellationToken)
    {
        return Context.Customers.AnyAsync(
            customer => customer.Email == email && customer.Id != customerId,
            cancellationToken);
    }

    public Task<bool> HasPurchasesAsync(Guid customerId, CancellationToken cancellationToken)
    {
        return Context.CustomerArticles.AnyAsync(
            customerArticle => customerArticle.CustomerId == customerId,
            cancellationToken);
    }

    public async Task<IReadOnlyList<CustomerArticleResponse>> GetPurchasedArticlesAsync(
        Guid customerId,
        CancellationToken cancellationToken)
    {
        var purchasedArticles =
            from customerArticle in Context.CustomerArticles
            join article in Context.Articles on customerArticle.ArticleId equals article.Id
            where customerArticle.CustomerId == customerId
            orderby customerArticle.PurchasedAt descending
            select new CustomerArticleResponse(
                customerArticle.Id,
                article.Id,
                article.Code,
                article.Description,
                customerArticle.Quantity,
                customerArticle.UnitPrice,
                customerArticle.PurchasedAt);

        return await purchasedArticles.ToListAsync(cancellationToken);
    }
}
