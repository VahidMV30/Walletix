namespace Walletix.Identity.Application.Features.Users.Queries.Me;

public class MeQueryHandle(IUsersRepository usersRepository, ICurrentUser currentUser) : IQueryHandler<MeQuery, ErrorOr<MeResponse>>
{
    public async Task<ErrorOr<MeResponse>> Handle(MeQuery query, CancellationToken cancellationToken)
    {
        var user = await usersRepository.GetByIdWithRolesAsync(currentUser.Id, cancellationToken);

        if (user is null) return AuthErrors.AccountNotFound;

        return new MeResponse(user.Id, user.FullName, user.Mobile, user.UserRoles.Select(x => x.Role.Name).ToList());
    }
}
