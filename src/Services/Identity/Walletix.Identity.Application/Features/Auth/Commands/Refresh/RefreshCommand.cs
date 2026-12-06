namespace Walletix.Identity.Application.Features.Auth.Commands.Refresh;

public record RefreshCommand(string? RefreshToken) : ICommand<ErrorOr<AuthResponse>>;
