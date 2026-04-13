using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using SupplyChain.Models;

namespace SupplyChain.Data.SeedData
{
    public static class RoleSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            // FIX: Using RoleModel explicitly
            var roleManager = serviceProvider.GetRequiredService<RoleManager<RoleModel>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<User>>();

            string[] roleNames = { "Admin", "User", "Manager", "WarehouseManager", "Procurement", "Sales" };

            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new RoleModel
                    {
                        Name = roleName,
                        NormalizedName = roleName.ToUpper(),
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }

            var adminEmail = "rakibchad01@gmail.com";
            var user = await userManager.FindByEmailAsync(adminEmail);

            if (user == null)
            {
                user = new User
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "Admin",
                    LastName = "User",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, "Admin@123");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Admin");
                }
            }
        }
    }
}