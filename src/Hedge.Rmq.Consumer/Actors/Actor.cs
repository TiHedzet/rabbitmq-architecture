using System.Collections.Concurrent;
using System.Diagnostics;
using System.Threading.Channels;
using Hedge.Rmq.Consumer.Telemetry;

namespace Hedge.Rmq.Consumer.Actors
{
    public sealed class Actor<TMessage>
    {
        private readonly Channel<TMessage> _mailbox;
        private readonly Func<TMessage, Task> _handler;
        private readonly Task _loop;
        private readonly string _id;

        public Actor(Func<TMessage, Task> handler, string id,  int capacity = 100)
        {
            _handler = handler;

            _mailbox = Channel.CreateBounded<TMessage>(new BoundedChannelOptions(capacity)
            {
                SingleReader = true,
                SingleWriter = false,
                FullMode = BoundedChannelFullMode.Wait
            });

            _loop = Task.Run(ProcessAsync);
            _id = id;
        }

        public void Tell(TMessage message)
        {
            _mailbox.Writer.TryWrite(message);
        }

        public async Task TellAsync(TMessage message, CancellationToken cancellationToken = default)
        {
            await _mailbox.Writer.WaitToWriteAsync(cancellationToken);
            await _mailbox.Writer.WriteAsync(message, cancellationToken);
        }

        private async Task ProcessAsync()
        {
            while (await _mailbox.Reader.WaitToReadAsync())
            {
                while (_mailbox.Reader.TryRead(out var message))
                {
                    var stopwatch = Stopwatch.StartNew();
                    await _handler(message);
                    stopwatch.Stop();
                    Metrics.ActorMetrics.MessagesProcessed.Add(1, new TagList{{"actor", _id}});
                    Metrics.ActorMetrics.ProcessingDuration.Record(stopwatch.ElapsedMilliseconds, new TagList{{"actor_id", _id}});
                }
            }
        }
    }
}