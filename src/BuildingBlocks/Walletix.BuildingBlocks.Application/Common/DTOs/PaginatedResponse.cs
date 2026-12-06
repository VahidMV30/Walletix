namespace Walletix.BuildingBlocks.Application.Common.DTOs;

public record PaginatedResponse<T>(List<T> Items, int PageIndex, int PageSize, string SearchString, int TotalCount)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
