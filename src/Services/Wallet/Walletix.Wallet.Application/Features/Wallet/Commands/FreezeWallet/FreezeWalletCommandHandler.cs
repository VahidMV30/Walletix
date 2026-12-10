namespace Walletix.Wallet.Application.Features.Wallet.Commands.FreezeWallet;

public class FreezeWalletCommandHandler(
    IWalletsRepository walletsRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<FreezeWalletCommand, ErrorOr<WalletResponse>>
{
    public async Task<ErrorOr<WalletResponse>> Handle(FreezeWalletCommand command, CancellationToken cancellationToken)
    {
        var wallet = await walletsRepository.GetByIdAsync(command.Id, cancellationToken);

        if (wallet is null) return WalletErrors.WalletNotFound;

        wallet.Status = WalletStatus.Frozen;

        await unitOfWork.CommitChangesAsync(cancellationToken);

        return wallet.Adapt<WalletResponse>();
    }
}
