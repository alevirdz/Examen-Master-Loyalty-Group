namespace LoyaltyStore.Business.Common;

public interface IRepository<TEntity> where TEntity : class
{
    Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken);

    Task<TEntity?> FindByIdAsync(Guid id, CancellationToken cancellationToken);

    void Add(TEntity entity);

    void Remove(TEntity entity);
}
