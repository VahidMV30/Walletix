namespace Walletix.Identity.Application.Features.Users.Commands.UpdateProfile;

public class UpdateProfileCommandHandler(
    IUsersRepository usersRepository,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<UpdateProfileCommand, ErrorOr<UserResponse>>
{
    public async Task<ErrorOr<UserResponse>> Handle(UpdateProfileCommand command, CancellationToken cancellationToken)
    {
        var user = await usersRepository.GetByIdWithRolesAsync(currentUser.Id, cancellationToken);

        if (user is null) return AuthErrors.AccountNotFound;

        user.FullName = command.FullName.Trim();

        await unitOfWork.CommitChangesAsync(cancellationToken);

        return new UserResponse(user.Id, user.FullName, user.Mobile, user.IsActive, user.UserRoles.Select(x => x.Role.Name).ToList());
    }
}
