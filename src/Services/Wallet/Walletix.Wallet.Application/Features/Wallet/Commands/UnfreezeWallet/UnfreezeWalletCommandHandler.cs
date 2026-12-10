namespace Walletix.Wallet.Application.Features.Wallet.Commands.UnfreezeWallet;

public class UnfreezeWalletCommandHandler(
    IWalletsRepository walletsRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<UnfreezeWalletCommand, ErrorOr<WalletResponse>>
{
    public async Task<ErrorOr<WalletResponse>> Handle(UnfreezeWalletCommand command, CancellationToken cancellationToken)
    {
        var wallet = await walletsRepository.GetByIdAsync(command.Id, cancellationToken);

        if (wallet is null) return WalletErrors.WalletNotFound;

        wallet.Status = WalletStatus.Active;

        await unitOfWork.CommitChangesAsync(cancellationToken);

        return wallet.Adapt<WalletResponse>();
    }
}
