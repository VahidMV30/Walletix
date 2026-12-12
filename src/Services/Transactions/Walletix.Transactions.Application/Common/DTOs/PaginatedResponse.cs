namespace Walletix.Transactions.Application.Common.DTOs;

public record PaginatedResponse<T>(List<T> Items, int PageIndex, int PageSize, TransactionType? Type, int TotalCount)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
