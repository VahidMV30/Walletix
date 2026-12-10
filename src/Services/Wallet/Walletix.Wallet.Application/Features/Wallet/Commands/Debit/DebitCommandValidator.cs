namespace Walletix.Wallet.Application.Features.Wallet.Commands.Debit;

public class DebitCommandValidator : AbstractValidator<DebitCommand>
{
    public DebitCommandValidator()
    {
        RuleFor(x => x.IdempotencyKey)
            .NotEmpty().WithMessage("کلید یکتا (IdempotencyKey) الزامی است.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("مبلغ باید بیشتر از 0 باشد.");
    }
}
