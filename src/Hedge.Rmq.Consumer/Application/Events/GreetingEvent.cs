using Hedge.Rmq.Consumer.MessageBus.Contracts;

namespace Hedge.Rmq.Consumer.Application.Events;

public class GreetingEvent : IMessage
{
    public string SenderId { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
