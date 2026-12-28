using LoyaltyStore.Business.Common;
using Microsoft.EntityFrameworkCore;

namespace LoyaltyStore.Data.Repositories;

public abstract class Repository<TEntity> : IRepository<TEntity> where TEntity : class
{
    protected Repository(LoyaltyStoreDbContext context)
    {
        Context = context;
    }

    protected LoyaltyStoreDbContext Context { get; }

    public virtual async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await Context.Set<TEntity>().AsNoTracking().ToListAsync(cancellationToken);
    }

    public virtual async Task<TEntity?> FindByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await Context.Set<TEntity>().FindAsync(new object[] { id }, cancellationToken);
    }

    public void Add(TEntity entity)
    {
        Context.Set<TEntity>().Add(entity);
    }

    public void Remove(TEntity entity)
    {
        Context.Set<TEntity>().Remove(entity);
    }
}
