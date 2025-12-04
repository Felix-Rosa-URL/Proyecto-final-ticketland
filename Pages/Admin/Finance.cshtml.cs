using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ticket_land.Data;
using ticket_land.Models;

namespace ticket_land.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class FinanceModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public FinanceModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public decimal TotalRevenue { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public int TotalConfirmedReservations { get; set; }
        public int MonthlyReservations { get; set; }
        public decimal AverageTicketPrice { get; set; }
        public List<RevenueByEvent> TopEvents { get; set; } = new List<RevenueByEvent>();
        public List<MonthlyRevenueData> MonthlyData { get; set; } = new List<MonthlyRevenueData>();

        public class RevenueByEvent
        {
            public string EventTitle { get; set; } = string.Empty;
            public decimal Revenue { get; set; }
            public int ReservationCount { get; set; }
        }

        public class MonthlyRevenueData
        {
            public string Month { get; set; } = string.Empty;
            public decimal Revenue { get; set; }
            public int ReservationCount { get; set; }
        }

        public async Task OnGetAsync()
        {
            // Total Revenue (all confirmed reservations)
            TotalRevenue = await _context.Reservations
                .Where(r => r.Status == ReservationStatus.Confirmed)
                .SumAsync(r => r.TotalPrice);

            // Monthly Revenue (current month)
            var startOfMonth = DateTime.SpecifyKind(new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1), DateTimeKind.Utc);
            MonthlyRevenue = await _context.Reservations
                .Where(r => r.Status == ReservationStatus.Confirmed &&
                           r.ReservationDate >= startOfMonth)
                .SumAsync(r => r.TotalPrice);

            // Total Confirmed Reservations
            TotalConfirmedReservations = await _context.Reservations
                .Where(r => r.Status == ReservationStatus.Confirmed)
                .CountAsync();

            // Monthly Reservations
            MonthlyReservations = await _context.Reservations
                .Where(r => r.Status == ReservationStatus.Confirmed &&
                           r.ReservationDate >= startOfMonth)
                .CountAsync();

            // Average Ticket Price
            if (TotalConfirmedReservations > 0)
            {
                var totalTickets = await _context.Reservations
                    .Where(r => r.Status == ReservationStatus.Confirmed)
                    .SumAsync(r => r.NumberOfTickets);

                AverageTicketPrice = totalTickets > 0 ? TotalRevenue / totalTickets : 0;
            }

            // Top 5 Events by Revenue
            TopEvents = await _context.Reservations
                .Where(r => r.Status == ReservationStatus.Confirmed)
                .Include(r => r.Event)
                .GroupBy(r => new { r.EventId, r.Event!.Title })
                .Select(g => new RevenueByEvent
                {
                    EventTitle = g.Key.Title,
                    Revenue = g.Sum(r => r.TotalPrice),
                    ReservationCount = g.Count()
                })
                .OrderByDescending(e => e.Revenue)
                .Take(5)
                .ToListAsync();

            // Last 6 months revenue
            var sixMonthsAgo = DateTime.UtcNow.AddMonths(-6);
            MonthlyData = _context.Reservations
                .Where(r => r.Status == ReservationStatus.Confirmed &&
                           r.ReservationDate >= sixMonthsAgo)
                .GroupBy(r => new { r.ReservationDate.Year, r.ReservationDate.Month })
                .AsEnumerable()
                .Select(g => new MonthlyRevenueData
                {
                    Month = $"{g.Key.Year}-{g.Key.Month:D2}",
                    Revenue = g.Sum(r => r.TotalPrice),
                    ReservationCount = g.Count()
                })
                .OrderBy(m => m.Month)
                .ToList();
        }
    }
}
