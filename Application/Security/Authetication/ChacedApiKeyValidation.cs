using Microsoft.Extensions.Caching.Distributed;

namespace Application.Security.Authetication
{
    public class ChacedApiKeyValidation : IChacedApiKeyValidation
    {
        private readonly IDistributedCache _distributedCache;
        public ChacedApiKeyValidation(IDistributedCache distributedCache)
        {
            _distributedCache = distributedCache;
        }
        public async Task<bool> IsValidApiKeyAsync(string apiKey)
        {
            if (string.IsNullOrEmpty(apiKey))
            {
                throw new ArgumentNullException(nameof(apiKey), "API key cannot be null or empty.");
            }
            try
            {
                var cachedApiKey = await _distributedCache.GetStringAsync(apiKey);
                if (string.IsNullOrEmpty(cachedApiKey))
                {
                    return false;
                }
               
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error validating API key: {ex.Message}");
            }
            return false; 
        }
    }
}
