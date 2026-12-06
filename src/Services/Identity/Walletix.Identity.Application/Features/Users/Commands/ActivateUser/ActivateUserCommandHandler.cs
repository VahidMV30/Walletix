namespace Walletix.Identity.Application.Features.Users.Commands.ActivateUser;

public class ActivateUserCommandHandler(
    IUsersRepository usersRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<ActivateUserCommand, ErrorOr<UserResponse>>
{
    public async Task<ErrorOr<UserResponse>> Handle(ActivateUserCommand command, CancellationToken cancellationToken)
    {
        var user = await usersRepository.GetByIdWithRolesAsync(command.UserId, cancellationToken);

        if (user is null) return UserErrors.UserNotFound;

        user.IsActive = true;

        await unitOfWork.CommitChangesAsync(cancellationToken);

        return new UserResponse(user.Id, user.FullName, user.Mobile, user.IsActive, user.UserRoles.Select(x => x.Role.Name).ToList());
    }
}
