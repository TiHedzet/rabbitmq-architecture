namespace Hedge.Rmq.Producer;

public class GreetingEvent
{
    public string SenderId { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
