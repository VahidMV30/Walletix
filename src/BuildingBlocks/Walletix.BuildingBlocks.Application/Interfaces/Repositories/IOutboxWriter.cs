namespace Walletix.BuildingBlocks.Application.Interfaces.Repositories;

public interface IOutboxWriter
{
    Task WriteAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken) where TEvent : class;
}
