using System.Linq.Expressions;
using RepositoryUsingEFCoreInMVC.Models;

namespace RepositoryUsingEFCoreInMVC.GenericRepository;

//Here, we are creating the IGenericRepository interface as a Generic Interface
//Here, we are applying the Generic Constraint 
//The constraint is, TEntity is going to be a BaseEntity<TId>
public interface IGenericRepository<TEntity, TId>
    where TEntity : BaseEntity<TId>
    where TId : notnull
{
    Task<TEntity?> GetByIdAsync(TId id);
    Task<TEntity?> FindAsync(Expression<Func<TEntity, bool>> predicate);

    Task<IEnumerable<TEntity>> GetAllAsync();

    Task AddAsync(TEntity entity);
    void Update(TEntity entity);
    void Delete(TEntity entity);
    Task SaveAsync();
}