namespace Walletix.Wallet.Application.Features.Wallet.Commands.Credit;

public class CreditCommandValidator : AbstractValidator<CreditCommand>
{
    public CreditCommandValidator()
    {
        RuleFor(x => x.IdempotencyKey)
            .NotEmpty().WithMessage("کلید یکتا (IdempotencyKey) الزامی است.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("مبلغ باید بیشتر از 0 باشد.");
    }
}
