using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ticket_land.Data;
using ticket_land.Models;

namespace ticket_land.Pages.Admin.Reservations
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Reservation> Reservations { get; set; } = default!;
        public IList<ReservationViewModel> ReservationViewModels { get; set; } = default!;

        public class ReservationViewModel
        {
            public string EventTitle { get; set; } = string.Empty;
            public string UserFullName { get; set; } = string.Empty;
            public DateTime ReservationDate { get; set; }
            public int NumberOfTickets { get; set; }
            public decimal TotalPrice { get; set; }
            public ReservationStatus Status { get; set; }
            public string StatusDisplay { get; set; } = string.Empty;
        }

        public async Task OnGetAsync()
        {
            Reservations = await _context.Reservations
                .Include(r => r.Event)
                .Include(r => r.User)
                .OrderByDescending(r => r.ReservationDate)
                .ToListAsync();

            var userIds = Reservations.Select(r => r.UserId).Distinct().ToList();
            var claims = await _context.UserClaims
                .Where(c => c.ClaimType == "FullName" && userIds.Contains(c.UserId))
                .ToDictionaryAsync(c => c.UserId, c => c.ClaimValue);

            ReservationViewModels = Reservations.Select(r => new ReservationViewModel
            {
                EventTitle = r.Event?.Title ?? string.Empty,
                UserFullName = claims.TryGetValue(r.UserId, out var name) ? name : r.User?.UserName ?? string.Empty,
                ReservationDate = r.ReservationDate,
                NumberOfTickets = r.NumberOfTickets,
                TotalPrice = r.TotalPrice,
                Status = r.Status,
                StatusDisplay = r.StatusDisplay
            }).ToList();
        }
    }
}
