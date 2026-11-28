using ECommerce.Domain.Contracts;
using ECommerce.Domain.Enitites.Common;
using ECommerce.Domain.Enitites.Products;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace ECommerce.Infrastructure.DataSeeding
{
    internal class CatalogDataSeeder(StoreDbContext _dbContext, ILogger<CatalogDataSeeder> _logger) : IDataSeeder
    {
        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                var pendingMigrations = await _dbContext.Database.GetAppliedMigrationsAsync();
                if (pendingMigrations.Any()) await _dbContext.Database.MigrateAsync();
                //Seeding
                var seedRoot = Path.Combine(AppContext.BaseDirectory, "DataSeed");
                var path = Path.Combine(seedRoot, "products");

                await SeedIfEmptyAsync<ProductBrand, int>(seedRoot, "brands.json", ct);
                await SeedIfEmptyAsync<ProductType, int>(seedRoot, "types.json", ct);
                await SeedIfEmptyAsync<Product, int>(seedRoot, "products.json", ct);

                var result = await _dbContext.SaveChangesAsync();

                if (result > 0) _logger.LogInformation($"{result} Rows Added");
                else _logger.LogInformation($"Database Already Seeded");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }
        private async Task SeedIfEmptyAsync<T, TKey>(string rootPath, string fileName, CancellationToken ct) where T : BaseEntity<TKey>
        {
            if (await _dbContext.Set<T>().AnyAsync())
            {
                _logger.LogInformation("Table Already Has Data");
                return;
            }

            var filePath = Path.Combine(rootPath, fileName);

            if (!File.Exists(filePath))
            {
                _logger.LogWarning("File Doesn't Exist");
                return;
            }

            using var fileStream = File.OpenRead(filePath);
            var items = await JsonSerializer.DeserializeAsync<List<T>>(fileStream, new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            }, ct);

            if (items?.Any() ?? false)
            {
                _dbContext.Set<T>().AddRange(items);
            }
        }
    }
}

