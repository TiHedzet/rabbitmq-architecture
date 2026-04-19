using Hedge.Rmq.Consumer.MessageBus.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace Hedge.Rmq.Consumer.MessageBus.Internal;

public class MessageRouter : IMessageRouter
{
    private readonly IServiceProvider serviceProvider;

    public MessageRouter(
        IServiceProvider serviceProvider)
    {
        this.serviceProvider = serviceProvider;
    }
    public async ValueTask RouteAsync<TMessage>(TMessage message, CancellationToken cancellationToken = default) where TMessage : IMessage
    {
        using var scope = serviceProvider.CreateScope();        
        IMessageHandler<TMessage>? handler = scope.ServiceProvider.GetRequiredService<IMessageHandler<TMessage>>();
        
        if (handler is null)
        {
            Console.WriteLine("Handler not found"); 
            return;
        }

        await handler.HandleAsync(message, cancellationToken);
    }
   
}
