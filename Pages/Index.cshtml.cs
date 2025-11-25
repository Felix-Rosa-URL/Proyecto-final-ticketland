using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ticket_land.Data;
using ticket_land.Models;

namespace ticket_land.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly ApplicationDbContext _context;

        public IndexModel(ILogger<IndexModel> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IList<Event> UpcomingEvents { get; set; } = default!;

        public async Task OnGetAsync()
        {
            UpcomingEvents = await _context.Events
                .Where(e => e.Date >= DateTime.UtcNow.Date)
                .OrderBy(e => e.Date)
                .Take(6) // Mostrar solo los próximos 6 eventos
                .ToListAsync();
        }
    }
}
