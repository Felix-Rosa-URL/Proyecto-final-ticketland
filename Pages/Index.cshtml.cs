using Microsoft.AspNetCore.Mvc;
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

        public IList<Event> Events { get; set; } = default!;
        public List<string> Categories { get; set; } = new List<string>();

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Category { get; set; }

        [BindProperty(SupportsGet = true)]
        public decimal? MinPrice { get; set; }

        [BindProperty(SupportsGet = true)]
        public decimal? MaxPrice { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? StartDate { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? EndDate { get; set; }

        public async Task OnGetAsync()
        {
            Categories = await _context.Events
                .Where(e => !string.IsNullOrEmpty(e.Category))
                .Select(e => e.Category!)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            var today = DateTime.UtcNow.Date;
            var query = _context.Events.Where(e => e.Date >= today).AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                query = query.Where(e =>
                    (e.Title != null && e.Title.Contains(SearchTerm)) ||
                    (e.Description != null && e.Description.Contains(SearchTerm)) ||
                    (e.Location != null && e.Location.Contains(SearchTerm)));
            }

            if (!string.IsNullOrWhiteSpace(Category))
            {
                query = query.Where(e => e.Category == Category);
            }

            if (MinPrice.HasValue)
            {
                query = query.Where(e => e.Price >= MinPrice.Value);
            }

            if (MaxPrice.HasValue)
            {
                query = query.Where(e => e.Price <= MaxPrice.Value);
            }

            if (StartDate.HasValue)
            {
                var startDateUtc = StartDate.Value.ToUniversalTime();
                query = query.Where(e => e.Date >= startDateUtc);
            }

            if (EndDate.HasValue)
            {
                var endDateUtc = EndDate.Value.ToUniversalTime();
                query = query.Where(e => e.Date <= endDateUtc);
            }

            Events = await query.OrderBy(e => e.Date).ToListAsync();
        }
    }
}
