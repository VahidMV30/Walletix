namespace Walletix.Identity.Infrastructure.Persistence.Repositories;

public class UsersRepository(IdentityDbContext dbContext) : BaseRepository<Guid, User>(dbContext), IUsersRepository
{
    public async Task<User?> GetByMobileAsync(string mobile, CancellationToken cancellationToken)
    {
        return await dbContext.Users.FirstOrDefaultAsync(x => x.Mobile == mobile, cancellationToken);
    }

    public async Task<User?> GetByMobileWithRolesAsync(string mobile, CancellationToken cancellationToken)
    {
        return await dbContext.Users
            .AsNoTracking()
            .Include(x => x.UserRoles)
            .ThenInclude(x => x.Role)
            .FirstOrDefaultAsync(x => x.Mobile == mobile, cancellationToken);
    }

    public async Task<User?> GetByIdWithRolesAsync(Guid id, CancellationToken cancellationToken)
    {
        return await dbContext.Users
            .Include(x => x.UserRoles)
            .ThenInclude(x => x.Role)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<PaginatedResponse<UserResponse>> GetPaginatedAsync(int pageIndex, int pageSize, string? searchString, CancellationToken cancellationToken)
    {
        pageIndex = Math.Max(pageIndex, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = dbContext.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            var search = searchString.Trim();
            query = query.Where(x => x.FullName.Contains(search) || x.Mobile.Contains(search));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(x => x.FullName)
            .ThenBy(x => x.Id)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new UserResponse(
                x.Id,
                x.FullName,
                x.Mobile,
                x.IsActive,
                x.UserRoles.Select(y => y.Role.Name).ToList()))
            .ToListAsync(cancellationToken);

        return new PaginatedResponse<UserResponse>(items, pageIndex, pageSize, searchString ?? "", totalCount);
    }
}
