using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ticket_land.Data;
using ticket_land.Models;

namespace ticket_land.Pages.Admin.Events
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IWebHostEnvironment _environment;

        public CreateModel(ApplicationDbContext context, UserManager<IdentityUser> userManager, IWebHostEnvironment environment)
        {
            _context = context;
            _userManager = userManager;
            _environment = environment;
        }

        [BindProperty]
        public Event Event { get; set; } = default!;

        [BindProperty]
        public IFormFile? ImageUpload { get; set; }

        public IActionResult OnGet()
        {
            // Establecer valores por defecto
            Event = new Event
            {
                Date = DateTime.Today.AddDays(7),
                Time = new TimeSpan(19, 0, 0),
                Price = 0,
                MaxCapacity = 100
            };
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Ignorar validaciones de navegación y campos autogenerados
            ModelState.Remove("Event.CreatedBy");
            ModelState.Remove("Event.CreatedById");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            Event.CreatedById = user.Id;
            Event.CreatedAt = DateTime.UtcNow;
            Event.Date = Event.Date.ToUniversalTime();

            // Manejo de subida de imagen
            if (ImageUpload != null)
            {
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + ImageUpload.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageUpload.CopyToAsync(fileStream);
                }

                Event.ImageUrl = "/uploads/" + uniqueFileName;
            }
            else
            {
                // Imagen por defecto si no se sube ninguna
                Event.ImageUrl = "/images/tech_workshop.png"; // Usar una existente como fallback
            }

            _context.Events.Add(Event);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Index");
        }
    }
}
