using GiveAid.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Controllers
{
    public class NGOController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NGOController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var query = _context.NGOs
                .Include(n => n.Programmes)
                .Where(n => n.IsActive)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(n => n.Name.Contains(term) ||
                                         n.Description.Contains(term) ||
                                         (n.City != null && n.City.Contains(term)));
            }

            ViewBag.SearchTerm = search;
            var ngos = await query.OrderByDescending(n => n.IsFeatured).ThenBy(n => n.Name).ToListAsync();
            return View(ngos);
        }

        public async Task<IActionResult> Details(int id)
        {
            var ngo = await _context.NGOs
                .Include(n => n.Programmes.OrderByDescending(p => p.StartDate))
                .FirstOrDefaultAsync(n => n.Id == id && n.IsActive);

            if (ngo == null)
            {
                return NotFound();
            }

            return View(ngo);
        }
    }
}
