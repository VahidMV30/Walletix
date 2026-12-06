namespace Walletix.Identity.Application.Features.Auth.Commands.ChangePassword;

public class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordCommandValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty().WithMessage("لطفا گذرواژه فعلی را وارد نمایید.");

        RuleFor(x => x.NewPassword)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("لطفا گذرواژه جدید را وارد نمایید.")
            .MustBeStrongPassword()
            .NotEqual(x => x.CurrentPassword).WithMessage("گذرواژه جدید نباید برابر با گذرواژه فعلی باشد.");

        RuleFor(x => x.ConfirmNewPassword)
            .Equal(x => x.NewPassword).WithMessage("گذرواژه جدید و تایید آن یکسان نیست.");
    }
}
