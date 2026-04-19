using System;
using System.Diagnostics;
using Hedge.Rmq.Consumer.Application.Events;
using Hedge.Rmq.Consumer.Application.Services;
using Hedge.Rmq.Consumer.Infrastructure.Contracts;
using Hedge.Rmq.Consumer.Telemetry;
using Microsoft.Extensions.Hosting;

namespace Hedge.Rmq.Consumer;

public class DatabaseFlushWorker : BackgroundService
{
    private readonly ICacheService cacheService;
    private readonly IGreetingRepository repository;

    public DatabaseFlushWorker(
        ICacheService cacheService,
        IGreetingRepository repository)
    {
        this.cacheService = cacheService;
        this.repository = repository;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        do
        {
            await ProcessAsync(stoppingToken);
            await Task.Delay(TimeSpan.FromSeconds(5));
            
        }
        while (!stoppingToken.IsCancellationRequested);
    }

    private async ValueTask ProcessAsync(CancellationToken cancellationToken)
    {
        foreach (var tuple in cacheService.GetCurrentValues())
        {
            var greetingEvent = new GreetingEvent()
            {
                Message = tuple.Value,
                SenderId = $"{tuple.Key}"
            };

            await repository.InsertAsync(greetingEvent, cancellationToken);
            Metrics.DatabaseMetrics.DatabaseWrites.Add(1);
        }
    }
}
