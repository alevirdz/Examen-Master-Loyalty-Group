using LoyaltyStore.Business.Common;
using LoyaltyStore.Entities.Stores;

namespace LoyaltyStore.Business.Stores;

public interface IStoreRepository : IRepository<Store>
{
    Task<IReadOnlyList<Guid>> GetExistingIdsAsync(IReadOnlyCollection<Guid> storeIds, CancellationToken cancellationToken);
}
