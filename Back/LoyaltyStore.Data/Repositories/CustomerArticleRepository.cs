using LoyaltyStore.Business.Purchases;
using LoyaltyStore.Entities.Purchases;

namespace LoyaltyStore.Data.Repositories;

public class CustomerArticleRepository : Repository<CustomerArticle>, ICustomerArticleRepository
{
    public CustomerArticleRepository(LoyaltyStoreDbContext context) : base(context)
    {
    }
}
