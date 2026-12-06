namespace Walletix.Identity.Application.Common.Messages;

public static class AuthMessages
{
    public const string AlreadyRegistered = "شما قبلا ثبت نام کرده اید. لطفا وارد شوید.";
    public const string InvalidCredentials = "شماره موبایل یا گذرواژه صحیح نیست.";
    public const string AccountDeactivated = "حساب کاربری شما غیرفعال شده است. لطفا با پشتیبانی تماس بگیرید.";
    public const string InvalidRefreshToken = "نشست شما نامعتبر یا منقضی شده است. لطفا دوباره وارد شوید.";
    public const string AccountNotFound = "حساب کاربری یافت نشد.";
    public const string IncorrectCurrentPassword = "گذرواژه فعلی صحیح نیست.";
}
