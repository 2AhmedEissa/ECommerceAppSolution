namespace ECommerce.Application.AppServices.Contracts
{
    public interface ICacheService
    {
        Task<string> GetDataAsync(string cacheKey, CancellationToken ct = default);
        Task SetDataAsync(string cacheKey, object cacheValue, TimeSpan? ttl, CancellationToken ct = default);
    }
}
