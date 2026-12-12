namespace Walletix.Transactions.Application.Common.DTOs;

public record PaginatedRequest(int PageIndex = 1, int PageSize = 10, TransactionType? Type = null);
