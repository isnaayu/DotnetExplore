using Microsoft.Extensions.Caching.Distributed;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Infrastructure.Extensions
{
    public static class DistributedCacheExtensions
    {
        private static JsonSerializerOptions serializerOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = null,
           WriteIndented = true,
           AllowTrailingCommas = true,
           DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull

        };

        public static Task SetAsync<T>(this IDistributedCache distributedCache, string key, T value)
        {
            return SetAsync(distributedCache, key, value, new DistributedCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromMinutes(30))
                .SetAbsoluteExpiration(TimeSpan.FromHours(1)));
        }

        public static Task SetAsync<T>(this IDistributedCache distributedCache, string key, T value, DistributedCacheEntryOptions options)
        {
            var bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(value, serializerOptions));
            return distributedCache.SetAsync(key, bytes, options);
        }
    }
}
