using System;
using System.Collections.Concurrent;

namespace Hedge.Rmq.Consumer.Actors;

public sealed class ActorSystem<TMessage>
{
    private readonly ConcurrentDictionary<int, Actor<TMessage>> _actors = new();
    private readonly Func<int, TMessage, Task> _handlerFactory;

    public ActorSystem(Func<int, TMessage, Task> handlerFactory)
    {
        _handlerFactory = handlerFactory;
    }

    public Actor<TMessage> Get(int key)
    {
        return _actors.GetOrAdd(key, k =>
            new Actor<TMessage>(msg => _handlerFactory(k, msg), $"{key}"));
    }
}