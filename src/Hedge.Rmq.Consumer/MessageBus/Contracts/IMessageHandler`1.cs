namespace Hedge.Rmq.Consumer.MessageBus.Contracts;

public interface IMessageHandler<in TMessage> where TMessage : IMessage
{
    ValueTask HandleAsync(
        TMessage message,
        CancellationToken cancellationToken = default);
}
