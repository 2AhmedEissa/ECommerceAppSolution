using ECommerce.Domain.Contracts;
using ECommerce.Infrastructure.Identity.Data;
using ECommerce.Infrastructure.Identity.Enitites;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ECommerce.Infrastructure.DataSeeding
{
    internal class IdentityDataSeeder : IDataSeeder
    {
        private readonly StoreIdentityDbContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<IdentityDataSeeder> _logger;

        public IdentityDataSeeder(StoreIdentityDbContext dbContext, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, ILogger<IdentityDataSeeder> logger)
        {
            _dbContext = dbContext;
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
        }
        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                var pendingMigration = await _dbContext.Database.GetPendingMigrationsAsync();
                if (pendingMigration.Any())
                {
                    await _dbContext.Database.MigrateAsync();
                }
                if (!await _roleManager.Roles.AnyAsync())
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                }
                if (!await _userManager.Users.AnyAsync())
                {
                    var admin = new ApplicationUser()
                    {
                        UserName = "AhmedOsama",
                        PhoneNumber = "01100177517",
                        Email = "ahmad@gmail.com",
                        FirstName = "Ahmed",
                        LastName = "Eissa",
                    };
                    var createResult = await _userManager.CreateAsync(admin, "P@ssw0rd");
                    if (createResult.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(admin, "SuperAdmin");
                    }
                    else
                    {
                        var errors = string.Join(';', createResult.Errors.Select(e => e.Description));
                        _logger.LogWarning($"Cannot Seed Default Admin :: {errors}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Identity Data Seeding Failed :: {ex.Message}");
                return;
            }
        }
    }
}
