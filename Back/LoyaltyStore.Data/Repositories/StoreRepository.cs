using LoyaltyStore.Business.Stores;
using LoyaltyStore.Entities.Stores;
using Microsoft.EntityFrameworkCore;

namespace LoyaltyStore.Data.Repositories;

public class StoreRepository : Repository<Store>, IStoreRepository
{
    public StoreRepository(LoyaltyStoreDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Guid>> GetExistingIdsAsync(
        IReadOnlyCollection<Guid> storeIds,
        CancellationToken cancellationToken)
    {
        return await Context.Stores
            .Where(store => storeIds.Contains(store.Id))
            .Select(store => store.Id)
            .ToListAsync(cancellationToken);
    }
}
