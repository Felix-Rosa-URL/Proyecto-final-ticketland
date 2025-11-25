using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ticket_land.Data;
using ticket_land.Models;

namespace ticket_land.Pages.Admin.Events
{
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public EditModel(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [BindProperty]
        public Event Event { get; set; } = default!;

        [BindProperty]
        public IFormFile? ImageUpload { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var eventToEdit = await _context.Events.FirstOrDefaultAsync(m => m.Id == id);
            if (eventToEdit == null)
            {
                return NotFound();
            }
            Event = eventToEdit;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Ignorar validaciones de campos que no se editan o se manejan manualmente
            ModelState.Remove("Event.CreatedBy");
            ModelState.Remove("Event.CreatedById");
            ModelState.Remove("ImageUpload");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var eventToUpdate = await _context.Events.FindAsync(Event.Id);
            if (eventToUpdate == null)
            {
                return NotFound();
            }

            // Actualizar campos
            eventToUpdate.Title = Event.Title;
            eventToUpdate.Description = Event.Description;
            eventToUpdate.Location = Event.Location;
            eventToUpdate.Date = Event.Date;
            eventToUpdate.Time = Event.Time;
            eventToUpdate.Price = Event.Price;
            eventToUpdate.MaxCapacity = Event.MaxCapacity;
            eventToUpdate.Category = Event.Category;
            eventToUpdate.UpdatedAt = DateTime.UtcNow;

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

                // Opcional: Eliminar imagen anterior si no es una de las default
                eventToUpdate.ImageUrl = "/uploads/" + uniqueFileName;
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EventExists(Event.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool EventExists(int id)
        {
            return _context.Events.Any(e => e.Id == id);
        }
    }
}
