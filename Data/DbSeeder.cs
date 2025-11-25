using Microsoft.AspNetCore.Identity;
using ticket_land.Models;

namespace ticket_land.Data
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            string[] roleNames = { "Admin", "User" };
            IdentityResult roleResult;

            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Crear usuario Admin por defecto si no existe
            var adminEmail = "admin@ticketland.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                };
                var createPowerUser = await userManager.CreateAsync(adminUser, "Admin123!");
                if (createPowerUser.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Crear usuario Normal por defecto
            var normalEmail = "user@ticketland.com";
            var normalUser = await userManager.FindByEmailAsync(normalEmail);

            if (normalUser == null)
            {
                normalUser = new IdentityUser
                {
                    UserName = normalEmail,
                    Email = normalEmail,
                    EmailConfirmed = true,
                };
                var createUser = await userManager.CreateAsync(normalUser, "User123!");
                if (createUser.Succeeded)
                {
                    await userManager.AddToRoleAsync(normalUser, "User");
                }
            }
        }
    }
}
