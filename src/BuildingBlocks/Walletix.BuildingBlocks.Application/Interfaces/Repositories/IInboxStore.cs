namespace Walletix.BuildingBlocks.Application.Interfaces.Repositories;

public interface IInboxStore
{
    Task<bool> ExistsAsync(Guid messageId, CancellationToken cancellationToken);
    Task AddAsync(Guid messageId, string type, CancellationToken cancellationToken);
}
