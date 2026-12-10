namespace Walletix.Wallet.Application.Features.Wallet.Commands.CreateWallet;

public class CreateWalletCommandHandler(
    IInboxStore inboxStore,
    IWalletsRepository walletRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<CreateWalletCommand, Unit>
{
    public async Task<Unit> Handle(CreateWalletCommand command, CancellationToken cancellationToken)
    {
        if (await inboxStore.ExistsAsync(command.MessageId, cancellationToken) || await walletRepository.ExistsAsync(x => x.UserId == command.UserId, cancellationToken))
            return Unit.Value;

        var newWallet = new UserWallet
        {
            Id = Guid.NewGuid(),
            UserId = command.UserId,
            OwnerFullName = command.OwnerFullName,
            OwnerMobile = command.OwnerMobile,
            Balance = 0,
            Status = WalletStatus.Active,
            Version = 1
        };

        await walletRepository.CreateAsync(newWallet, cancellationToken);

        await inboxStore.AddAsync(command.MessageId, nameof(UserRegisteredIntegrationEvent), cancellationToken);

        await unitOfWork.CommitChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
