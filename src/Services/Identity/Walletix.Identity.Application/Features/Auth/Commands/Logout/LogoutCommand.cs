namespace Walletix.Identity.Application.Features.Auth.Commands.Logout;

public record LogoutCommand(string? RefreshToken) : ICommand<Unit>;
