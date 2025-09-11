namespace ServiceCatalogue.Business.Services.PageServices
{
    public interface IPageCacheService
    {
        Task<int> GetPageIdByControllerAsync(string controller);
        Task WarmupCacheAsync();
        Task InvalidateCacheAsync();
    }
}
