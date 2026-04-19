namespace Hedge.Rmq.Consumer.MessageBus.Contracts;

public interface IMessageRouter
{
    ValueTask RouteAsync<TMessage>(
        TMessage message,
        CancellationToken cancellationToken = default) 
    where TMessage : IMessage;
}
