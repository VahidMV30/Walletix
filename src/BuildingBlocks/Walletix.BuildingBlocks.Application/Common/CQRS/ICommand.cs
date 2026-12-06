namespace Walletix.BuildingBlocks.Application.Common.CQRS;

public interface ICommand : IRequest<Unit>
{

}

public interface ICommand<out TResponse> : IRequest<TResponse>
{

}
