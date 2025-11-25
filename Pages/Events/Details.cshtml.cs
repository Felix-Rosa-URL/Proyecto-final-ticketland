using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ticket_land.Data;
using ticket_land.Models;

namespace ticket_land.Pages.Events
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public DetailsModel(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public Event Event { get; set; } = default!;

        [BindProperty]
        public Reservation Reservation { get; set; } = new Reservation();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Event = await _context.Events.FirstOrDefaultAsync(m => m.Id == id);

            if (Event == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Event = await _context.Events.FirstOrDefaultAsync(m => m.Id == id);

            if (Event == null)
            {
                return NotFound();
            }

            if (!User.Identity.IsAuthenticated)
            {
                return Challenge();
            }

            // Validar capacidad
            if (Reservation.NumberOfTickets > Event.AvailableCapacity)
            {
                ModelState.AddModelError("Reservation.NumberOfTickets", $"Solo quedan {Event.AvailableCapacity} tickets disponibles.");
                return Page();
            }

            var user = await _userManager.GetUserAsync(User);
            
            Reservation.EventId = Event.Id;
            Reservation.UserId = user.Id;
            Reservation.ReservationDate = DateTime.UtcNow;
            Reservation.TotalPrice = Event.Price * Reservation.NumberOfTickets;
            Reservation.Status = ReservationStatus.Confirmed; // Confirmación automática por ahora

            _context.Reservations.Add(Reservation);
            
            // Actualizar capacidad del evento
            Event.CurrentReservations += Reservation.NumberOfTickets;
            
            await _context.SaveChangesAsync();

            return RedirectToPage("/Reservations/MyReservations");
        }
    }
}
