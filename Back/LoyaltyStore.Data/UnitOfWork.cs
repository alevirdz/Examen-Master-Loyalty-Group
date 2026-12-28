using LoyaltyStore.Business.Common;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LoyaltyStore.Data;

public class UnitOfWork : IUnitOfWork
{
    private const int UniqueIndexViolation = 2601;
    private const int UniqueConstraintViolation = 2627;
    private const int ForeignKeyViolation = 547;

    private readonly LoyaltyStoreDbContext _context;

    public UnitOfWork(LoyaltyStoreDbContext context)
    {
        _context = context;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConflictException("Otra persona modificó este registro, intenta de nuevo", exception);
        }
        catch (DbUpdateException exception) when (IsConstraintViolation(exception))
        {
            throw new ConflictException("El cambio entra en conflicto con otro registro", exception);
        }
    }

    private static bool IsConstraintViolation(DbUpdateException exception)
    {
        return exception.InnerException is SqlException
        {
            Number: UniqueIndexViolation or UniqueConstraintViolation or ForeignKeyViolation
        };
    }
}
