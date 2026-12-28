using LoyaltyStore.Business.Common;
using LoyaltyStore.Entities.Customers;

namespace LoyaltyStore.Business.Customers;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> FindByEmailAsync(string email, CancellationToken cancellationToken);

    Task<bool> IsEmailUsedByAnotherCustomerAsync(string email, Guid customerId, CancellationToken cancellationToken);

    Task<bool> HasPurchasesAsync(Guid customerId, CancellationToken cancellationToken);

    Task<IReadOnlyList<CustomerArticleResponse>> GetPurchasedArticlesAsync(Guid customerId, CancellationToken cancellationToken);
}
