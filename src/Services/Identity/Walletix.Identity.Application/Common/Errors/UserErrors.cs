namespace Walletix.Identity.Application.Common.Errors;

public static class UserErrors
{
    public static Error UserNotFound => Error.NotFound("Users.NotFound", UserMessages.UserNotFound);
}
