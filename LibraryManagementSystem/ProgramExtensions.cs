using LibraryManagementSystem.Contexts;
using LibraryManagementSystem.DataSeeding;
using LibraryManagementSystem.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem
{
    public static class ProgramExtensions
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbcontext = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();

            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var pendingMigration = (await dbcontext.Database.GetPendingMigrationsAsync()).ToList();
            if (pendingMigration.Count > 0)
            {
                logger.LogInformation($"Applying {pendingMigration.Count} Pending Migrations");
                await dbcontext.Database.MigrateAsync();
            }

            // Seed Identity
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            await IdentityDataSeeding.SeedidentityAsync(roleManager, userManager,dbcontext, logger);
        }
    }
}
