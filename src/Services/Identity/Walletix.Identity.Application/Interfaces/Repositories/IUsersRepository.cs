namespace Walletix.Identity.Application.Interfaces.Repositories;

public interface IUsersRepository : IBaseRepository<Guid, User>
{
    Task<User?> GetByMobileAsync(string mobile, CancellationToken cancellationToken);
    Task<User?> GetByMobileWithRolesAsync(string mobile, CancellationToken cancellationToken);
    Task<User?> GetByIdWithRolesAsync(Guid id, CancellationToken cancellationToken);
    Task<PaginatedResponse<UserResponse>> GetPaginatedAsync(int pageIndex, int pageSize, string? searchString, CancellationToken cancellationToken);
}
