namespace Walletix.Wallet.Application.Features.Wallet.Commands.Debit;

public class DebitCommandHandler(
    ICurrentUser currentUser,
    IWalletsRepository walletsRepository,
    IProcessedOperationsRepository processedOperationsRepository,
    IOutboxWriter outboxWriter,
    IUnitOfWork unitOfWork) : ICommandHandler<DebitCommand, ErrorOr<WalletResponse>>
{
    public async Task<ErrorOr<WalletResponse>> Handle(DebitCommand command, CancellationToken cancellationToken)
    {
        var userId = currentUser.Id;

        var wallet = await walletsRepository.GetByUserIdAsync(userId, cancellationToken);

        if (wallet is null) return WalletErrors.WalletNotFound;

        if (await processedOperationsRepository.ExistsAsync(x => x.WalletId == wallet.Id && x.IdempotencyKey == command.IdempotencyKey, cancellationToken))
            return wallet.Adapt<WalletResponse>();

        if (wallet.Status == WalletStatus.Frozen) return WalletErrors.WalletFrozen;

        if (wallet.Balance < command.Amount) return WalletErrors.InsufficientBalance;

        wallet.Balance -= command.Amount;
        wallet.Version++;

        var newProcessedOperation = new ProcessedOperation
        {
            WalletId = wallet.Id,
            IdempotencyKey = command.IdempotencyKey
        };

        await processedOperationsRepository.CreateAsync(newProcessedOperation, cancellationToken);

        await outboxWriter.WriteAsync(new WalletDebitedIntegrationEvent(
            Guid.NewGuid(),
            wallet.Id,
            wallet.UserId,
            command.Amount,
            wallet.Balance,
            null,
            DateTime.UtcNow), cancellationToken);

        await unitOfWork.CommitChangesAsync(cancellationToken);

        return wallet.Adapt<WalletResponse>();
    }
}
