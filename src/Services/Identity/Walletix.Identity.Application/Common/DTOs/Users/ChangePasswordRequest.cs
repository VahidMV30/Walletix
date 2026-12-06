namespace Walletix.Identity.Application.Common.DTOs.Users;

public record ChangePasswordRequest(string CurrentPassword, string NewPassword, string ConfirmNewPassword);
