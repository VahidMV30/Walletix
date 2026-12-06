namespace Walletix.Identity.Application.Features.Auth.Commands.Register;

public record RegisterCommand(string FullName, string Mobile, string Password, string ConfirmPassword) : ICommand<ErrorOr<AuthResponse>>;
