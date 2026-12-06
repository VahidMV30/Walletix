namespace Walletix.Identity.Application.Features.Auth.Commands.Login;

public record LoginCommand(string Mobile, string Password) : ICommand<ErrorOr<AuthResponse>>;
