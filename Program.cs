using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ticket_land.Data;

namespace ticket_land
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(connectionString));
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>();

            // Configuración de la cookie de autenticación
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.ExpireTimeSpan = TimeSpan.FromDays(14); // Duración cuando "Recordarme" está activo
                options.SlidingExpiration = true;
                options.LoginPath = "/Account/Login";
                options.LogoutPath = "/Logout";
                options.AccessDeniedPath = "/Account/AccessDenied";
            });

            builder.Services.AddRazorPages();
            builder.Services.AddControllers();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();
            app.MapControllers();

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    var context = services.GetRequiredService<ApplicationDbContext>();
                    Console.WriteLine("Aplicando migraciones...");
                    context.Database.Migrate();
                    Console.WriteLine("Migraciones aplicadas correctamente.");

                    Console.WriteLine("Sembrando base de datos...");
                    var seedTask = DbSeeder.SeedRolesAndAdminAsync(services);
                    seedTask.Wait();
                    if (seedTask.IsFaulted)
                    {
                       Console.WriteLine($"Error en seeding: {seedTask.Exception}");
                    }
                    Console.WriteLine("Base de datos sembrada correctamente.");

                    var userCount = context.Users.Count();
                    Console.WriteLine($"Usuarios actuales en BD: {userCount}");
                }
                catch (Exception ex)
                {
                    var logger = services.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "Un error ocurrió al sembrar la base de datos.");
                    Console.WriteLine($"ERROR CRÍTICO EN BD: {ex.Message}");
                }
            }

            app.Run();
        }
    }
}
