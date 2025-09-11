using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace ServiceCatalogue.Business.Services.PageServices
{
    public class PageCacheService : IPageCacheService
    {
        private readonly IPageService _pageService;
        private readonly IMemoryCache _cache;
        private readonly ILogger<PageCacheService> _logger;
        private readonly TimeSpan _cacheExpiration = TimeSpan.FromHours(1);
        private const string CACHE_PREFIX = "PageId_Controller_";

        public PageCacheService(IPageService pageService, IMemoryCache cache, ILogger<PageCacheService> logger)
        {
            _pageService = pageService;
            _cache = cache;
            _logger = logger;
        }

        public async Task<int> GetPageIdByControllerAsync(string controller)
        {
            var cacheKey = $"{CACHE_PREFIX}{controller.ToLowerInvariant()}";

            if (_cache.TryGetValue(cacheKey, out int pageId))
            {
                return pageId;
            }

            // Load from database and cache
            pageId = await _pageService.GetPageIdByControllerAsync(controller);
            if (pageId > 0)
            {
                _cache.Set(cacheKey, pageId, _cacheExpiration);
            }

            return pageId;
        }

        public async Task WarmupCacheAsync()
        {
            try
            {
                _logger.LogInformation("Warming up page cache...");
                var mapping = await _pageService.GetControllerPageMappingAsync();

                foreach (var kvp in mapping)
                {
                    var cacheKey = $"{CACHE_PREFIX}{kvp.Key.ToLowerInvariant()}";
                    _cache.Set(cacheKey, kvp.Value, _cacheExpiration);
                }

                _logger.LogInformation("Page cache warmed up with {Count} entries", mapping.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error warming up page cache");
            }
        }

        public Task InvalidateCacheAsync()
        {
            // In a real implementation, you'd track cache keys and remove them
            // For simplicity, we'll let them expire naturally
            _logger.LogInformation("Page cache invalidation requested");
            return Task.CompletedTask;
        }
    }
}
