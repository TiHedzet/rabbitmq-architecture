using System;

namespace Hedge.Rmq.Service.Common;

public class ConfigurationMessage
{
    public int WorkerId { get; set; }
    public string MessageRoutingKey { get; set; } = string.Empty;
}
