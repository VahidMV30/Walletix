namespace Walletix.Identity.Application.Features.Users.Commands.UpdateProfile;

public class UpdateProfileCommandValidator : AbstractValidator<UpdateProfileCommand>
{
    public UpdateProfileCommandValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("لطفا نام و نام خانوادگی را وارد نمایید.")
            .Length(3, 50).WithMessage("نام و نام خانوادگی باید حداقل 3 و حداکثر 50 کاراکتر باشد.");
    }
}
