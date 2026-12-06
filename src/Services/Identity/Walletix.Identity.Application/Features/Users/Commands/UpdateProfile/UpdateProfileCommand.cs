namespace Walletix.Identity.Application.Features.Users.Commands.UpdateProfile;

public record UpdateProfileCommand(string FullName) : ICommand<ErrorOr<UserResponse>>;
