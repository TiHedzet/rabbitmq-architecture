using Hedge.Rmq.Consumer.Application.Events;

namespace Hedge.Rmq.Consumer.Infrastructure.Contracts;

public interface IGreetingRepository
{
    public ValueTask InsertAsync(
        GreetingEvent @event,
        CancellationToken cancellationToken = default);
}
