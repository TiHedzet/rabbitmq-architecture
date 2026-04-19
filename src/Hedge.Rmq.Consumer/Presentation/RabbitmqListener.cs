using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text.Json;
using Hedge.Rmq.Consumer.Actors;
using Hedge.Rmq.Consumer.Application.Events;
using Hedge.Rmq.Consumer.MessageBus.Contracts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using OpenTelemetry.Trace;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Hedge.Rmq.Consumer.Presentation;

public class RabbitmqListener : BackgroundService
{
    private const string ExchangeName = "hedge.test.exchange";
    public static readonly ActivitySource activitySource = new ActivitySource("Rabbitmq.Consumer");
    private readonly IConfiguration configuration;
    private readonly ConnectionFactory connectionFactory;
    private readonly IMessageBus messageBus;
    private IConnection? connection;
    private ConcurrentDictionary<int, IChannel> channels = new();
    private ActorSystem<GreetingEvent> actorSystem = default!;


    public RabbitmqListener(
        IConfiguration configuration,
        ConnectionFactory connectionFactory,
        IMessageBus messageBus)
    {
        this.configuration = configuration;
        this.connectionFactory = connectionFactory;
        this.messageBus = messageBus;
    }

    public override async Task StartAsync(CancellationToken cancellationToken)
    {
        var workerCount = configuration.GetSection("WorkerCount").Get<int>();
        const string exchange = "hedge.test.exchange";
        connection = await connectionFactory.CreateConnectionAsync(cancellationToken)
            ?? throw new InvalidOperationException("Connection returned as null");

        var channelConfiguration = new CreateChannelOptions(
            publisherConfirmationsEnabled: true,
            publisherConfirmationTrackingEnabled: true,
            consumerDispatchConcurrency: Convert.ToUInt16(workerCount));

        for (int i = 0; i < workerCount; ++i)
        {
            var channel = await connection.CreateChannelAsync(
                options: channelConfiguration,
                cancellationToken: cancellationToken);
            string queueName = $"hedge.consumer.{i}";
            await channel.ExchangeDeclareAsync(
                exchange: exchange,
                ExchangeType.Topic,
                cancellationToken: cancellationToken
            );
            var queue = await channel.QueueDeclareAsync(
                queue: queueName,
                cancellationToken: cancellationToken);
            await channel.QueueBindAsync(
                exchange: ExchangeName,
                queue: queueName,
                routingKey: $"producer.{i}",
                cancellationToken: cancellationToken);

            Console.WriteLine($"Declared queue {queue}");

            channels.TryAdd(i, channel);
        }

        actorSystem = new ActorSystem<GreetingEvent>(async (producerId, msg) =>
            {
                await messageBus.PublishAsync(msg, CancellationToken.None);
            });

        await base.StartAsync(cancellationToken);
    }
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var workerCount = configuration.GetSection("WorkerCount").Get<int>();
        List<Task> workerTasks = [];
        for (int i = 0; i < workerCount; ++i)
        {
            CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
            workerTasks.Add(RunAsync(i, cancellationToken: cts.Token));
        }

        return Task.WhenAll(workerTasks);
    }

    public async Task RunAsync(
        int workerId,
        CancellationToken cancellationToken)
    {
        
        
        var channel = channels[workerId];
        string queueName = $"hedge.consumer.{workerId}";

        var asyncConsumer = new AsyncEventingBasicConsumer(channel);
        asyncConsumer.ReceivedAsync += async (sender, eventArguments) =>
        {
            using var activity = activitySource.StartActivity("ProcessMessage");
            try {
                var body = JsonSerializer.Deserialize<GreetingEvent>(eventArguments.Body.Span);
                
                activity?.SetTag("workerId", workerId);

                if (body is null)
                {
                    return;
                }
                await actorSystem.Get(int.Parse(body.SenderId)).TellAsync(body);
                await channel.BasicAckAsync(eventArguments.DeliveryTag, false, cancellationToken);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                activity?.AddException(ex);
                Console.Error.WriteLine($"An exception ocurred: {ex.Message}");
            }
        };

        await channel.BasicQosAsync(
            prefetchSize: 0,
            prefetchCount: 1_000,
            global: false,
            cancellationToken: cancellationToken
        );
       
        await channel.BasicConsumeAsync(
            queue: queueName,
            autoAck: false,
            consumer: asyncConsumer,
            cancellationToken: cancellationToken
        );
    }
}
