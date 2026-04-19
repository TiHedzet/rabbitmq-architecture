
using System.Threading.Channels;
using Hedge.Rmq.Consumer.MessageBus.Contracts;
using Hedge.Rmq.Consumer.Telemetry;

namespace Hedge.Rmq.Consumer.MessageBus.Internal;

public class MessageBus : IMessageBus
{
    private readonly ChannelWriter<IMessage> writer;

    public MessageBus(ChannelWriter<IMessage> writer)
    {
        this.writer = writer;
    }

    public async ValueTask PublishAsync<TMessage>(
        TMessage message,
        CancellationToken cancellationToken = default) 
    where TMessage : IMessage
    {
        Metrics.DispatcherMetrics.DispatcherQueueSize.Add(1);
        await writer.WaitToWriteAsync(cancellationToken);
        await writer.WriteAsync(message, cancellationToken);
    }
}
