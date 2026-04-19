namespace Hedge.Rmq.Service.Common;

public class MessagingConstants
{
    public static class ExchangeConstants
    {
        public const string MessageExchange = "hedge.test.exchange";
        public const string ConfigurationExchange = "hedge.test.configuration";
    }

    public static class QueueConstants
    {
        public const string ConfigurationQueue = "hedge.test.configuration";
    }

    public static class RoutingKeyConstants
    {
        public const string ConfigurationRoutingKey = "hedge.test.configuration";
    }
}
