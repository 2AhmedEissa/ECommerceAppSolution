using ECommerce.Domain.Contracts;
using StackExchange.Redis;

namespace ECommerce.Infrastructure.Repositories
{
    internal class CacheRepository : ICacheRepository
    {
        private readonly IDatabase _database;

        public CacheRepository(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase();
        }
        public async Task<string?> GetAsync(string cacheKey, CancellationToken ct)
        {
            var value = await _database.StringGetAsync(cacheKey);
            return value.IsNullOrEmpty ? null : value.ToString();
        }

        public async Task SetAsync(string cacheKey, string cacheValue, TimeSpan? ttl = null, CancellationToken ct = default)
        {
            await _database.StringSetAsync(cacheKey, cacheValue, ttl ?? TimeSpan.FromDays(2));
        }
    }
}
