using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using ticket_land.Models;

namespace ticket_land.Data
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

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
                    await userManager.AddClaimAsync(adminUser, new Claim("FullName", "Junior Paulino"));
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
                    await userManager.AddClaimAsync(normalUser, new Claim("FullName", "Junior Paulino"));
                    await userManager.AddToRoleAsync(normalUser, "User");
                }
            }

            // Seed sample events
            if (!context.Events.Any())
            {
                var events = new List<Event>
                {
                    new Event
                    {
                        Title = "Concierto de Rock Dominicano",
                        Description = "Un increíble concierto con las mejores bandas de rock dominicano. Música en vivo, buena energía y mucho entretenimiento.",
                        Date = DateTime.UtcNow.AddDays(7),
                        MaxCapacity = 500,
                        CreatedAt = DateTime.UtcNow,
                        CreatedById = adminUser.Id
                    },
                    new Event
                    {
                        Title = "Festival de Jazz en la Playa",
                        Description = "Disfruta de un festival de jazz al atardecer en las hermosas playas de Punta Cana. Artistas internacionales y locales.",
                        Date = DateTime.UtcNow.AddDays(14),
                        MaxCapacity = 300,
                        CreatedAt = DateTime.UtcNow,
                        CreatedById = adminUser.Id
                    },
                    new Event
                    {
                        Title = "Noche de Stand-Up Comedy",
                        Description = "Ríete hasta llorar con los mejores comediantes dominicanos. Una noche llena de humor y diversión.",
                        Date = DateTime.UtcNow.AddDays(21),
                        MaxCapacity = 200,
                        CreatedAt = DateTime.UtcNow,
                        CreatedById = adminUser.Id
                    },
                    new Event
                    {
                        Title = "Exposición de Arte Contemporáneo",
                        Description = "Descubre las obras de artistas emergentes dominicanos. Una experiencia cultural única en el corazón de Santo Domingo.",
                        Date = DateTime.UtcNow.AddDays(10),
                        MaxCapacity = 150,
                        CreatedAt = DateTime.UtcNow,
                        CreatedById = adminUser.Id
                    },
                    new Event
                    {
                        Title = "Taller de Cocina Dominicana",
                        Description = "Aprende a preparar los platos tradicionales dominicanos con chefs expertos. Incluye degustación al final.",
                        Date = DateTime.UtcNow.AddDays(5),
                        MaxCapacity = 50,
                        CreatedAt = DateTime.UtcNow,
                        CreatedById = adminUser.Id
                    }
                };

                context.Events.AddRange(events);
                await context.SaveChangesAsync();
            }
        }
    }
}
