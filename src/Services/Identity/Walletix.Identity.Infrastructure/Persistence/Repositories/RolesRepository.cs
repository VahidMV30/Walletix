namespace Walletix.Identity.Infrastructure.Persistence.Repositories;

public class RolesRepository(IdentityDbContext dbContext) : BaseRepository<Guid, Role>(dbContext), IRolesRepository
{
    public async Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken)
    {
        return await dbContext.Roles.AsNoTracking().FirstOrDefaultAsync(x => x.Name == name, cancellationToken);
    }
}
