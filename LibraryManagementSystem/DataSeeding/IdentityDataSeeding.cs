using LibraryManagementSystem.Contexts;
using LibraryManagementSystem.Entities;
using LibraryManagementSystem.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.DataSeeding
{
    public class IdentityDataSeeding
    {
        public static async Task SeedidentityAsync(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager,LibraryDbContext context, ILogger logger)
        {
            if (!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
            }

            if (!userManager.Users.Any())
            {
                var superAdmin = new ApplicationUser()
                {
                    FirstName = "Library",
                    LastName = "Admin",
                    UserName = "LibraryAdmin",
                    Email = "Admin@Library.com",
                    PhoneNumber = "01009876543",

                };

                var admin = new ApplicationUser()
                {
                    FirstName = "Front",
                    LastName = "Desk",
                    UserName = "FrontDesk",
                    Email = "FDesk@Library.com",
                    PhoneNumber = "01001234567",
                };

                var res = await userManager.CreateAsync(superAdmin, "P@ssw0rd");
                if (res.Succeeded)
                    await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");

                res = await userManager.CreateAsync(admin, "P@ssw0rd");
                if (res.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");

                logger.LogInformation("Identity users Seeded");

                //
                if (!context.Admins.Any())
                {
                    var adminUsers = await userManager.Users
                        .Where(u => u.Email == "Admin@Library.com" || u.Email == "FDesk@Library.com")
                        .ToListAsync();

                    foreach (var user in adminUsers)
                    {
                        context.Admins.Add(new Admin
                        {
                            UserId = user.Id,
                            FullName = $"{user.FirstName} {user.LastName}",
                            Email = user.Email!,                       
                            Phone = user.PhoneNumber!,
                        });
                    }

                    await context.SaveChangesAsync();
                    logger.LogInformation("Admin domain profiles Seeded");
                }
            }
        }
    }
}
