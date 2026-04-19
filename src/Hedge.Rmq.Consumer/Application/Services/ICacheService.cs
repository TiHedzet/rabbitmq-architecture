using System;

namespace Hedge.Rmq.Consumer.Application.Services;

public interface ICacheService
{
    void AddToCache(
        int workerId,
        string message);
    
    List<KeyValuePair<int, string>> GetCurrentValues();
}
