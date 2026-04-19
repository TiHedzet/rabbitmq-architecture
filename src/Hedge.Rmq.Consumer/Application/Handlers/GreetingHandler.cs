using Hedge.Rmq.Consumer.Application.Events;
using Hedge.Rmq.Consumer.Application.Services;
using Hedge.Rmq.Consumer.Infrastructure.Contracts;
using Hedge.Rmq.Consumer.MessageBus.Contracts;

namespace Hedge.Rmq.Consumer.Application.Handlers;


public class GreetingHandler : IMessageHandler<GreetingEvent>
{
    private readonly ICacheService cacheService;

    public GreetingHandler(ICacheService cacheService)
    {
        this.cacheService = cacheService;
    }
    public async ValueTask HandleAsync(
        GreetingEvent message,
        CancellationToken cancellationToken = default)
    {
        cacheService.AddToCache(int.Parse(message.SenderId), message.Message);    
    }
}
