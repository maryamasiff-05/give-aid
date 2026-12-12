using GiveAid.Data;
using GiveAid.Models;
using GiveAid.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class QueriesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public QueriesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(QueryStatus? status)
        {
            var query = _context.Queries
                .Include(q => q.Replies)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(q => q.Status == status.Value);
            }

            ViewBag.SelectedStatus = status;
            var items = await query.OrderByDescending(q => q.CreatedAt).ToListAsync();
            return View(items);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var q = await _context.Queries
                .Include(x => x.Replies).ThenInclude(r => r.AdminUser)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (q == null) return NotFound();

            var vm = new AdminQueryReplyViewModel
            {
                Query = q,
                NewStatus = q.Status == QueryStatus.Open ? QueryStatus.Resolved : q.Status
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reply(int id, AdminQueryReplyViewModel model)
        {
            var q = await _context.Queries
                .Include(x => x.Replies).ThenInclude(r => r.AdminUser)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (q == null) return NotFound();

            if (string.IsNullOrWhiteSpace(model.ReplyMessage))
            {
                ModelState.AddModelError(nameof(model.ReplyMessage), "Please enter a reply message.");
                model.Query = q;
                return View("Details", model);
            }

            var adminId = _userManager.GetUserId(User)!;
            _context.QueryReplies.Add(new QueryReply
            {
                QueryId = q.Id,
                AdminUserId = adminId,
                ReplyMessage = model.ReplyMessage.Trim(),
                RepliedAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });

            q.Status = model.NewStatus;
            q.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Reply sent and query status updated.";
            return RedirectToAction(nameof(Details), new { id = q.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, QueryStatus status)
        {
            var q = await _context.Queries.FindAsync(id);
            if (q == null) return NotFound();

            q.Status = status;
            q.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Query #{q.Id} status updated to {status}.";
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
