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
            // Get all unique categories
            Categories = await _context.Events
                .Where(e => !string.IsNullOrEmpty(e.Category))
                .Select(e => e.Category!)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            // Use UTC for all date comparisons to match PostgreSQL timestamp with time zone
            var today = DateTime.UtcNow.Date;

            // Start with all future events
            var query = _context.Events
                .Where(e => e.Date >= today)
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                query = query.Where(e =>
                    e.Title.Contains(SearchTerm) ||
                    e.Description.Contains(SearchTerm) ||
                    e.Location.Contains(SearchTerm));
            }

            // Apply category filter
            if (!string.IsNullOrWhiteSpace(Category))
            {
                query = query.Where(e => e.Category == Category);
            }

            // Apply price range filters
            if (MinPrice.HasValue)
            {
                query = query.Where(e => e.Price >= MinPrice.Value);
            }

            if (MaxPrice.HasValue)
            {
                query = query.Where(e => e.Price <= MaxPrice.Value);
            }

            // Apply date range filters with UTC conversion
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

            // Execute query and order by date
            Events = await query
                .OrderBy(e => e.Date)
                .ToListAsync();
        }
    }
}
