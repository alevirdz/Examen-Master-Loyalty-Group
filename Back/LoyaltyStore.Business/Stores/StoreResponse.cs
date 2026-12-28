using LoyaltyStore.Entities.Stores;

namespace LoyaltyStore.Business.Stores;

public record StoreResponse(Guid Id, string BranchName, string Address)
{
    public static StoreResponse FromStore(Store store)
    {
        return new StoreResponse(store.Id, store.BranchName, store.Address);
    }
}
