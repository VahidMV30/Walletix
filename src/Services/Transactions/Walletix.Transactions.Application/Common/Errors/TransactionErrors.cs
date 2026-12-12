namespace Walletix.Transactions.Application.Common.Errors;

public static class TransactionErrors
{
    public static Error NotFound => Error.NotFound("Transactions.NotFound", TransactionMessages.NotFound);
}
