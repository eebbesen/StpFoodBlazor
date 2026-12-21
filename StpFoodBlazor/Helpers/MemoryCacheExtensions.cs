using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace StpFoodBlazor.Helpers
{
    public static class MemoryCacheExtensions
    {
        // Removes key itself and every "key:..." group member (see CacheKeys.GroupMember)
        public static void RemoveGroup(this IMemoryCache cache, string key)
        {
            cache.Remove(key);

            if (cache is MemoryCache memoryCache)
            {
                var prefix = key + ":";
                foreach (var member in memoryCache.Keys.OfType<string>().Where(k => k.StartsWith(prefix, StringComparison.Ordinal)).ToArray())
                {
                    cache.Remove(member);
                }
            }
        }

        // True when key itself or any "key:..." group member is cached
        public static bool ContainsGroup(this IMemoryCache cache, string key)
        {
            if (cache.TryGetValue(key, out _))
            {
                return true;
            }

            var prefix = key + ":";
            return cache is MemoryCache memoryCache &&
                memoryCache.Keys.OfType<string>().Any(k => k.StartsWith(prefix, StringComparison.Ordinal) && cache.TryGetValue(k, out _));
        }

        public static async Task<T> GetOrFetchAsync<T>(
            this IMemoryCache cache,
            string key,
            Func<Task<T?>> fetch,
            TimeSpan expiry,
            ILogger logger,
            T defaultValue) where T : class
        {
            if (cache.TryGetValue(key, out T? cached))
            {
                logger.LogInformation("Cache hit for key '{Key}'.", key);
                return cached ?? defaultValue;
            }

            try
            {
                var result = await fetch();
                if (result is not null)
                {
                    cache.Set(key, result, new MemoryCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = expiry
                    });
                    logger.LogInformation("Cache populated for key '{Key}'.", key);
                }
                return result ?? defaultValue;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to fetch data for cache key '{Key}'.", key);
                return defaultValue;
            }
        }
    }
}
