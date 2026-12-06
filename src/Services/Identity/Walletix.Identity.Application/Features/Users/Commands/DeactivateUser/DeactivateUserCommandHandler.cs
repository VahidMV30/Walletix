namespace Walletix.Identity.Application.Features.Users.Commands.DeactivateUser;

public class DeactivateUserCommandHandler(
    IUsersRepository usersRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<DeactivateUserCommand, ErrorOr<UserResponse>>
{
    public async Task<ErrorOr<UserResponse>> Handle(DeactivateUserCommand command, CancellationToken cancellationToken)
    {
        var user = await usersRepository.GetByIdWithRolesAsync(command.UserId, cancellationToken);

        if (user is null) return UserErrors.UserNotFound;

        user.IsActive = false;

        await unitOfWork.CommitChangesAsync(cancellationToken);

        return new UserResponse(user.Id, user.FullName, user.Mobile, user.IsActive, user.UserRoles.Select(x => x.Role.Name).ToList());
    }
}
