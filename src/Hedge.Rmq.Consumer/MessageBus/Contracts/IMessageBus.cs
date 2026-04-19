namespace Hedge.Rmq.Consumer.MessageBus.Contracts;

public interface IMessageBus
{
    ValueTask PublishAsync<TMessage>(
        TMessage message,
        CancellationToken cancellationToken = default) 
    where TMessage : IMessage;
}
