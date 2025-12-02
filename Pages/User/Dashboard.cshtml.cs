using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ticket_land.Data;
using ticket_land.Models;

namespace ticket_land.Pages.User
{
    [Authorize]
    public class DashboardModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public DashboardModel(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public int TotalReservations { get; set; }
        public int UpcomingEvents { get; set; }
        public decimal TotalSpent { get; set; }
        public List<Reservation> RecentReservations { get; set; } = new List<Reservation>();

        public async Task OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return;
            }

            var userId = user.Id;

            // Total de reservas del usuario
            TotalReservations = await _context.Reservations
                .Where(r => r.UserId == userId)
                .CountAsync();

            // Eventos próximos (reservas confirmadas con eventos futuros)
            UpcomingEvents = await _context.Reservations
                .Include(r => r.Event)
                .Where(r => r.UserId == userId &&
                           r.Status == ReservationStatus.Confirmed &&
                           r.Event!.Date >= DateTime.SpecifyKind(DateTime.UtcNow.Date, DateTimeKind.Utc))
                .CountAsync();

            // Total gastado (reservas confirmadas)
            TotalSpent = await _context.Reservations
                .Where(r => r.UserId == userId && r.Status == ReservationStatus.Confirmed)
                .SumAsync(r => r.TotalPrice);

            // Últimas 5 reservas
            RecentReservations = await _context.Reservations
                .Include(r => r.Event)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.ReservationDate)
                .Take(5)
                .ToListAsync();
        }
    }
}
