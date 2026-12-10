namespace Walletix.Wallet.Application.Features.Wallet.Queries.GetPaginatedWallets;

public record GetPaginatedWalletsQuery(int PageIndex, int PageSize, string? SearchString) : IQuery<PaginatedResponse<WalletResponse>>;
