namespace Walletix.Identity.Application.Features.Users.Queries.GetPaginatedUsers;

public record GetPaginatedUsersQuery(int PageIndex, int PageSize, string? SearchString) : IQuery<PaginatedResponse<UserResponse>>;
