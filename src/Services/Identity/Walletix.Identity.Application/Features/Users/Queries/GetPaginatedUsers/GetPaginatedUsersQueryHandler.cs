namespace Walletix.Identity.Application.Features.Users.Queries.GetPaginatedUsers;

public class GetPaginatedUsersQueryHandler(IUsersRepository usersRepository) : IQueryHandler<GetPaginatedUsersQuery, PaginatedResponse<UserResponse>>
{
    public async Task<PaginatedResponse<UserResponse>> Handle(GetPaginatedUsersQuery query, CancellationToken cancellationToken)
    {
        return await usersRepository.GetPaginatedAsync(query.PageIndex, query.PageSize, query.SearchString, cancellationToken);
    }
}
