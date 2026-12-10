namespace Walletix.Wallet.Application.Features.Wallet.Queries.GetPaginatedWallets;

public class GetPaginatedWalletsQueryHandler(IWalletsRepository walletsRepository) : IQueryHandler<GetPaginatedWalletsQuery, PaginatedResponse<WalletResponse>>
{
    public async Task<PaginatedResponse<WalletResponse>> Handle(GetPaginatedWalletsQuery query, CancellationToken cancellationToken)
    {
        return await walletsRepository.GetPaginatedAsync(query.PageIndex, query.PageSize, query.SearchString, cancellationToken);
    }
}
