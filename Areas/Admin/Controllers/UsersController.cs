using GiveAid.Data;
using GiveAid.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public UsersController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var query = _userManager.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(u =>
                    u.FullName.Contains(term) ||
                    (u.Email != null && u.Email.Contains(term)) ||
                    (u.City != null && u.City.Contains(term)) ||
                    (u.Profession != null && u.Profession.Contains(term)));
            }

            var users = await query.OrderByDescending(u => u.CreatedAt).ToListAsync();
            var userRoles = new Dictionary<string, string>();
            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                userRoles[u.Id] = roles.Any() ? string.Join(", ", roles) : "User";
            }

            ViewBag.SearchTerm = search;
            ViewBag.UserRoles = userRoles;
            return View(users);
        }

        public async Task<IActionResult> Details(string id)
        {
            var user = await _context.Users
                .Include(u => u.Donations).ThenInclude(d => d.Cause)
                .Include(u => u.ProgrammeParticipations).ThenInclude(pp => pp.Programme)
                .Include(u => u.Queries)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null) return NotFound();

            ViewBag.Roles = await _userManager.GetRolesAsync(user);
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            if (user.Id == _userManager.GetUserId(User))
            {
                TempData["ErrorMessage"] = "You cannot deactivate your own active Admin account.";
                return RedirectToAction(nameof(Index));
            }

            user.IsActive = !user.IsActive;
            user.UpdatedAt = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            TempData["SuccessMessage"] = $"Member account {user.Email} is now {(user.IsActive ? "Active" : "Suspended")}.";
            return RedirectToAction(nameof(Index));
        }
    }
}
