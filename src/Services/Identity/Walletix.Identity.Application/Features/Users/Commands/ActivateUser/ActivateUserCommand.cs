namespace Walletix.Identity.Application.Features.Users.Commands.ActivateUser;

public record ActivateUserCommand(Guid UserId) : ICommand<ErrorOr<UserResponse>>;
