namespace Walletix.Identity.Application.Features.Users.Commands.DeactivateUser;

public record DeactivateUserCommand(Guid UserId) : ICommand<ErrorOr<UserResponse>>;
