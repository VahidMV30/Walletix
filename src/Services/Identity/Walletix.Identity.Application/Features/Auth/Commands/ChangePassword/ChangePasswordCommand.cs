namespace Walletix.Identity.Application.Features.Auth.Commands.ChangePassword;

public record ChangePasswordCommand(string CurrentPassword, string NewPassword, string ConfirmNewPassword) : ICommand<ErrorOr<AuthResponse>>;
