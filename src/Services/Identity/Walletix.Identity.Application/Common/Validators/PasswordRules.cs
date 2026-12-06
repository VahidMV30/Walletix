namespace Walletix.Identity.Application.Common.Validators;

public static class PasswordRules
{
    public static IRuleBuilderOptions<T, string> MustBeStrongPassword<T>(this IRuleBuilder<T, string> rule) => rule
        .MinimumLength(8).WithMessage("گذرواژه باید حداقل ۸ کاراکتر باشد.")
        .MaximumLength(64).WithMessage("گذرواژه نباید بیشتر از ۶۴ کاراکتر باشد.")
        .Matches("[A-Z]").WithMessage("گذرواژه باید حداقل یک حرف بزرگ انگلیسی داشته باشد.")
        .Matches("[a-z]").WithMessage("گذرواژه باید حداقل یک حرف کوچک انگلیسی داشته باشد.")
        .Matches("[0-9]").WithMessage("گذرواژه باید حداقل یک عدد داشته باشد.")
        .Matches("[^a-zA-Z0-9]").WithMessage("گذرواژه باید حداقل یک نماد (مثل !@#$) داشته باشد.");
}
