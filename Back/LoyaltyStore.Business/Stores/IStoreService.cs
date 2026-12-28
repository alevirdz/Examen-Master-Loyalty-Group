using LoyaltyStore.Business.Common;

namespace LoyaltyStore.Business.Stores;

public interface IStoreService : ICrudService<StoreRequest, StoreRequest, StoreResponse>
{
}
