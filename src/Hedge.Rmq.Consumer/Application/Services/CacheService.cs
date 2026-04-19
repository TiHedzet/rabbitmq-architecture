using System;
using System.Collections.Concurrent;
using Hedge.Rmq.Consumer.Infrastructure.Contracts;

namespace Hedge.Rmq.Consumer.Application.Services;

public class CacheService : ICacheService
{
    private readonly IGreetingRepository repository;
    private ConcurrentDictionary<int, Dictionary<int, string>> cache = new();

    public CacheService(IGreetingRepository repository)
    {
        this.repository = repository;
    }
    public void AddToCache(
        int workerId,
        string message)
    {
        int hashedKey = workerId % Environment.ProcessorCount;
        cache.AddOrUpdate(
            hashedKey,
            addValueFactory: _ =>
            {
                return new Dictionary<int, string>(){{workerId, message}};
            }, 
            updateValueFactory: (_, current) =>
            {
                current.TryAdd(workerId, message);
                return current;
            });
    }

    public List<KeyValuePair<int, string>> GetCurrentValues()
    {
        return Interlocked.Exchange(ref cache, new())
        .SelectMany(item => item.Value.ToList())
        .ToList();
    }
}
