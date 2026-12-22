namespace ECommerce.Domain.Contracts
{
    public interface ICacheRepository
    {
        Task<string?> GetAsync(string cacheKey, CancellationToken ct);
        Task SetAsync(string cacheKey, string cacheValue, TimeSpan? ttl = null, CancellationToken ct = default);
    }
}
