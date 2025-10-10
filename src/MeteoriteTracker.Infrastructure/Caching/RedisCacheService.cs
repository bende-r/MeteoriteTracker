using System.Text.Json;

using MeteoriteTracker.Application.Constants;
using MeteoriteTracker.Application.Interfaces;

using Microsoft.Extensions.Caching.Distributed;

using StackExchange.Redis;

namespace MeteoriteTracker.Infrastructure.Caching;

public class RedisCacheService : ICacheService
{
    private readonly IDistributedCache _distributedCache;
    private readonly IDatabase _redisDb;

    public RedisCacheService(IDistributedCache distributedCache, IConnectionMultiplexer redisConnection)
    {
        _distributedCache = distributedCache;
        _redisDb = redisConnection.GetDatabase();
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default) where T : class
    {
        string? cachedValue = await _distributedCache.GetStringAsync(key, cancellationToken);
        return cachedValue is null ? null : JsonSerializer.Deserialize<T>(cachedValue);
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan absoluteExpiration, CancellationToken cancellationToken = default) where T : class
    {
        var options = new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = absoluteExpiration };
        string jsonValue = JsonSerializer.Serialize(value);
        await _distributedCache.SetStringAsync(key, jsonValue, options, cancellationToken);

        await _redisDb.SetAddAsync(CacheKeys.MeteoritesTag, key);
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        await _distributedCache.RemoveAsync(key, cancellationToken);
    }

    public async Task InvalidateTagAsync(string tag, CancellationToken cancellationToken = default)
    {
        var members = await _redisDb.SetMembersAsync(tag);
        var keys = members.Select(m => (RedisKey)m.ToString()).ToArray();

        if (keys.Length > 0)
        {
            await _redisDb.KeyDeleteAsync(keys);
        }

        await _redisDb.KeyDeleteAsync(tag);
    }
}