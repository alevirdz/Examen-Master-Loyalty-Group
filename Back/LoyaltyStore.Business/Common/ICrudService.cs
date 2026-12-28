namespace LoyaltyStore.Business.Common;

public interface ICrudService<TCreateRequest, TUpdateRequest, TResponse>
{
    Task<IReadOnlyList<TResponse>> GetAllAsync(CancellationToken cancellationToken);

    Task<TResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<TResponse> CreateAsync(TCreateRequest request, CancellationToken cancellationToken);

    Task<TResponse> UpdateAsync(Guid id, TUpdateRequest request, CancellationToken cancellationToken);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
