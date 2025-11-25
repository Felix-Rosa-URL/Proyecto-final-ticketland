using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ticket_land.Data;
using ticket_land.Models;

namespace ticket_land.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class DashboardModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DashboardModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public int TotalEvents { get; set; }
        public int TotalReservations { get; set; }
        public decimal TotalRevenue { get; set; }

        public async Task OnGetAsync()
        {
            TotalEvents = await _context.Events.CountAsync();
            TotalReservations = await _context.Reservations.CountAsync();
            
            // Calcular ingresos solo de reservas confirmadas (o todas si se prefiere estimación)
            TotalRevenue = await _context.Reservations
                .Where(r => r.Status == ReservationStatus.Confirmed)
                .SumAsync(r => r.TotalPrice);
        }
    }
}
