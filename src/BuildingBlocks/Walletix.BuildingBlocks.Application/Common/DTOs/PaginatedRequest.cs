namespace Walletix.BuildingBlocks.Application.Common.DTOs;

public record PaginatedRequest(int PageIndex = 1, int PageSize = 10, string? SearchString = null);
