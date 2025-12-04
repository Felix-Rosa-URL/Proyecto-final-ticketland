using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ticket_land.Data;
using ticket_land.Models;

namespace ticket_land.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Event> Events { get; set; } = default!;

        public async Task OnGetAsync()
        {
            var today = DateTime.UtcNow.Date;
            Events = await _context.Events
                .Where(e => e.Date >= today)
                .OrderBy(e => e.Date)
                .ToListAsync();
        }
    }
}
