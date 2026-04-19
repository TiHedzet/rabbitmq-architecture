using System.Threading.Channels;
using Hedge.Rmq.Consumer.MessageBus.Contracts;
using Hedge.Rmq.Consumer.Telemetry;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Hedge.Rmq.Consumer.MessageBus;

public class MessageDispatcher : BackgroundService
{
    private readonly ChannelReader<IMessage> reader;
    private readonly IConfiguration configuration;
    private readonly IMessageRouter messageRouter;

    public MessageDispatcher(
        ChannelReader<IMessage> reader,
        IConfiguration configuration,
        IMessageRouter messageRouter)
    {
        this.reader = reader;
        this.configuration = configuration;
        this.messageRouter = messageRouter;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        List<Task> workers = [];

        int workerCount = configuration.GetSection("WorkerCount").Get<int>();

        for (var i = 0; i < Environment.ProcessorCount; ++i)
        {
            workers.Add(DispatchMessage(stoppingToken));
        }

        return Task.WhenAll(workers);
    }

    private async Task DispatchMessage(CancellationToken cancellationToken)
    {
        while (await reader.WaitToReadAsync(cancellationToken))
        {
            while (reader.TryRead(out IMessage? msg))
            {
                Metrics.DispatcherMetrics.DispatcherQueueSize.Add(-1);
                dynamic message = msg;
                await messageRouter.RouteAsync(message, cancellationToken);
            }
        }
    }
}
