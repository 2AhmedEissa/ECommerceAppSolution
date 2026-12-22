using ECommerce.Application.AppServices.Contracts;
using ECommerce.Domain.Contracts;
using System.Text.Json;

namespace ECommerce.Application.AppServices.Services
{
    internal class CacheService : ICacheService
    {
        private readonly ICacheRepository _cacheRepo;

        public CacheService(ICacheRepository cacheRepo)
        {
            _cacheRepo = cacheRepo;
        }
        public Task<string?> GetDataAsync(string cacheKey, CancellationToken ct)
        => _cacheRepo.GetAsync(cacheKey, ct);

        public async Task SetDataAsync(string cacheKey, object cacheValue, TimeSpan? ttl, CancellationToken ct)
        {
            var jsonVal = JsonSerializer.Serialize(cacheValue, new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });
            await _cacheRepo.SetAsync(cacheKey, jsonVal, ttl, ct);
        }
    }
}
