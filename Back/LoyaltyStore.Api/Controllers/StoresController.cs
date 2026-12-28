using LoyaltyStore.Business.Stores;

namespace LoyaltyStore.Api.Controllers;

public class StoresController : CrudController<StoreRequest, StoreRequest, StoreResponse>
{
    public StoresController(IStoreService storeService) : base(storeService)
    {
    }
}
