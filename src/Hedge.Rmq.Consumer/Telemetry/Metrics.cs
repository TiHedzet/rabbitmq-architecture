using System;
using System.Diagnostics.Metrics;

namespace Hedge.Rmq.Consumer.Telemetry;

public static class Metrics
{
    public static class ListenerMetrics
    {
        public static readonly Meter Meter = new("ListenerMeter");
        public static readonly Counter<int> MessagesProcessed = Meter.CreateCounter<int>("messages_processed");
        public static readonly Counter<int> MessagesEnqueued = Meter.CreateCounter<int>("messages_enqueued");
        public static readonly Counter<int> MessagesDequeued = Meter.CreateCounter<int>("messages_dequeued");
        
    }

    public static class ActorMetrics
    {
        public static readonly Meter Meter = new("ActorMeter");
        public static readonly Counter<int> MessagesProcessed = Meter.CreateCounter<int>("actor_messages_processed");
        public static readonly Histogram<double> ProcessingDuration = Meter.CreateHistogram<double>("actor_processing_duration", "ms");

    }

    public static class DispatcherMetrics
    {
        public static readonly Meter Meter = new("DispatcherMeter");
        public static readonly UpDownCounter<int> DispatcherQueueSize = Meter.CreateUpDownCounter<int>("dispatcher_queue_size");
    }

    public static class DatabaseMetrics
    {
        public static readonly Meter Meter = new("DatabaseWorkerMeter");
        public static readonly Counter<int> DatabaseWrites = Meter.CreateCounter<int>("database_writes");
    }
}
