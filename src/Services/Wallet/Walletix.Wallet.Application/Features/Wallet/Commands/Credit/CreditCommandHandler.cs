namespace Walletix.Wallet.Application.Features.Wallet.Commands.Credit;

public class CreditCommandHandler(
    ICurrentUser currentUser,
    IWalletsRepository walletsRepository,
    IProcessedOperationsRepository processedOperationsRepository,
    IOutboxWriter outboxWriter,
    IUnitOfWork unitOfWork) : ICommandHandler<CreditCommand, ErrorOr<WalletResponse>>
{
    public async Task<ErrorOr<WalletResponse>> Handle(CreditCommand command, CancellationToken cancellationToken)
    {
        var userId = currentUser.Id;

        var wallet = await walletsRepository.GetByUserIdAsync(userId, cancellationToken);

        if (wallet is null) return WalletErrors.WalletNotFound;

        if (await processedOperationsRepository.ExistsAsync(x => x.WalletId == wallet.Id && x.IdempotencyKey == command.IdempotencyKey, cancellationToken))
            return wallet.Adapt<WalletResponse>();

        if (wallet.Status == WalletStatus.Frozen) return WalletErrors.WalletFrozen;

        wallet.Balance += command.Amount;
        wallet.Version++;

        var newProcessedOperation = new ProcessedOperation
        {
            WalletId = wallet.Id,
            IdempotencyKey = command.IdempotencyKey
        };

        await processedOperationsRepository.CreateAsync(newProcessedOperation, cancellationToken);

        await outboxWriter.WriteAsync(
            new WalletCreditedIntegrationEvent(
                Guid.NewGuid(),
                wallet.Id,
                wallet.UserId,
                command.Amount,
                wallet.Balance,
                null,
                DateTime.UtcNow),
            cancellationToken);

        await unitOfWork.CommitChangesAsync(cancellationToken);

        return wallet.Adapt<WalletResponse>();
    }
}
