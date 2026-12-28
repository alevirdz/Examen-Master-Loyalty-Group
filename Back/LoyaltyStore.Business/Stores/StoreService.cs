using LoyaltyStore.Business.Common;
using LoyaltyStore.Entities.Stores;

namespace LoyaltyStore.Business.Stores;

public class StoreService : IStoreService
{
    private readonly IStoreRepository _storeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public StoreService(IStoreRepository storeRepository, IUnitOfWork unitOfWork)
    {
        _storeRepository = storeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<StoreResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var stores = await _storeRepository.GetAllAsync(cancellationToken);

        return stores.Select(StoreResponse.FromStore).ToList();
    }

    public async Task<StoreResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var store = await GetStoreOrThrowAsync(id, cancellationToken);

        return StoreResponse.FromStore(store);
    }

    public async Task<StoreResponse> CreateAsync(StoreRequest request, CancellationToken cancellationToken)
    {
        var store = new Store(request.BranchName, request.Address);

        _storeRepository.Add(store);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return StoreResponse.FromStore(store);
    }

    public async Task<StoreResponse> UpdateAsync(Guid id, StoreRequest request, CancellationToken cancellationToken)
    {
        var store = await GetStoreOrThrowAsync(id, cancellationToken);

        store.UpdateDetails(request.BranchName, request.Address);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return StoreResponse.FromStore(store);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var store = await GetStoreOrThrowAsync(id, cancellationToken);

        _storeRepository.Remove(store);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Store> GetStoreOrThrowAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _storeRepository.FindByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("No se encontró la tienda");
    }
}
