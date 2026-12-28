using LoyaltyStore.Business.Common;

namespace LoyaltyStore.Business.Customers;

public interface ICustomerService : ICrudService<CreateCustomerRequest, UpdateCustomerRequest, CustomerResponse>
{
    Task<IReadOnlyList<CustomerArticleResponse>> GetPurchasedArticlesAsync(Guid id, CancellationToken cancellationToken);
}
