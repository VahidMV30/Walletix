namespace Walletix.Wallet.Application.Features.Wallet.Queries.GetMyWallet;

public class GetMyWalletQueryHandler(ICurrentUser currentUser, IWalletsRepository walletsRepository) : IQueryHandler<GetMyWalletQuery, ErrorOr<WalletResponse>>
{
    public async Task<ErrorOr<WalletResponse>> Handle(GetMyWalletQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.Id;

        var wallet = await walletsRepository.GetByUserIdAsync(userId, cancellationToken);

        if (wallet is null) return WalletErrors.WalletNotFound;

        return wallet.Adapt<WalletResponse>();
    }
}
