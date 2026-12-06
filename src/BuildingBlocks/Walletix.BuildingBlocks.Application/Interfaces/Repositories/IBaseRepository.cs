namespace Walletix.BuildingBlocks.Application.Interfaces.Repositories;

public interface IBaseRepository<in TKey, T> where T : class
{
    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken);
    Task<T?> GetByIdAsync(TKey id, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken);
    Task CreateAsync(T entity, CancellationToken cancellationToken);
}
