namespace Walletix.Identity.Application.Interfaces.Repositories;

public interface IRolesRepository : IBaseRepository<Guid, Role>
{
    Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken);
}
