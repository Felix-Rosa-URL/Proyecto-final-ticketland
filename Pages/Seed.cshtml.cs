using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ticket_land.Data;

namespace ticket_land.Pages
{
    [AllowAnonymous]
    public class SeedModel : PageModel
    {
        private readonly IServiceProvider _serviceProvider;

        public SeedModel(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public string Message { get; set; } = "Starting...";

        public async Task OnGetAsync()
        {
            try
            {
                await DbSeeder.SeedRolesAndAdminAsync(_serviceProvider);
                Message = "Database seeded successfully!";
            }
            catch (Exception ex)
            {
                Message = $"Error seeding database: {ex.Message}";
            }
        }
    }
}
