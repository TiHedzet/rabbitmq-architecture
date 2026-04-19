using System.Threading.Channels;
using Hedge.Rmq.Consumer.Application.Events;
using Hedge.Rmq.Consumer.Application.Handlers;
using Hedge.Rmq.Consumer.Application.Services;
using Hedge.Rmq.Consumer.Infrastructure;
using Hedge.Rmq.Consumer.Infrastructure.Contracts;
using Hedge.Rmq.Consumer.MessageBus;
using Hedge.Rmq.Consumer.MessageBus.Contracts;
using Hedge.Rmq.Consumer.MessageBus.Internal;
using Hedge.Rmq.Consumer.Presentation;
using Hedge.Rmq.Consumer.Telemetry;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using RabbitMQ.Client;

namespace Hedge.Rmq.Consumer;

internal class Program
{
    private static async Task Main(string[] args)
    {
        var workerCountParameter = args.Length > 0 ? args[0] : "0";
        var builder = Host.CreateApplicationBuilder();
        var configuration = new Dictionary<string, string?>() 
        { 
            { "WorkerCount", "25" },
            {"ConnectionStrings:Default", "Server=db;Port=5432;Database={0};User Id=root;Password=root;"},
        };

        var connectionFactory = new ConnectionFactory
        {
            HostName = Environment.GetEnvironmentVariable("RABBITMQ_HOST") ?? "localhost",
            UserName = "root",
            Password = "root",
            Port = 5672
        };

        var channelOptions = new BoundedChannelOptions(1_000)
        {
            SingleReader = false,
            SingleWriter = false,
            FullMode = BoundedChannelFullMode.Wait
        };
        var channel = Channel.CreateBounded<IMessage>(channelOptions);

        builder.Services.AddHostedService<MessageDispatcher>();
        builder.Configuration
            .AddInMemoryCollection(initialData: configuration)
            .AddEnvironmentVariables();
        builder.Services.AddHostedService<RabbitmqListener>();
        builder.Services.AddHostedService<DatabaseFlushWorker>();
        builder.Services.AddSingleton<IMessageHandler<GreetingEvent>, GreetingHandler>();
        builder.Services.AddSingleton<IDataSourceProvider, DataSourceProvider>();
        builder.Services.AddSingleton<IGreetingRepository, GreetingRepository>();
        builder.Services.AddSingleton(connectionFactory);
        builder.Services.AddSingleton(_ => channel.Writer);
        builder.Services.AddSingleton(_ => channel.Reader);
        builder.Services.AddSingleton<IMessageRouter, MessageRouter>();
        builder.Services.AddSingleton<IMessageBus, MessageBus.Internal.MessageBus>();
        builder.Services.AddSingleton<ICacheService, CacheService>();

        builder.Services.AddOpenTelemetry()
            .ConfigureResource(resource =>
            {
                resource.AddService(
                    serviceName: "Hedge.Rmq.Consumer",
                    serviceInstanceId: Environment.MachineName
                );
            })
            .WithTracing(builder =>
            {
                builder.AddSource(RabbitmqListener.activitySource.Name)
                    .SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("MyRabbitConsumer"));
            })
            .WithMetrics(builder =>
            {
                builder.AddMeter(
                    Metrics.ActorMetrics.Meter.Name,
                    Metrics.DispatcherMetrics.Meter.Name,
                    Metrics.DatabaseMetrics.Meter.Name);
            })
            .UseOtlpExporter(
                OpenTelemetry.Exporter.OtlpExportProtocol.Grpc,
                new Uri("http://otel:4317"));

        var host = builder.Build();
        await host.RunAsync();
    }
}