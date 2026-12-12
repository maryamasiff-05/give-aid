using GiveAid.Data;
using GiveAid.Models;
using GiveAid.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DonationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DonationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? searchTerm, int? causeId, DonationStatus? status)
        {
            var query = _context.Donations
                .Include(d => d.Cause)
                .Include(d => d.User)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(d =>
                    d.TransactionId.Contains(term) ||
                    d.DonorName.Contains(term) ||
                    d.DonorEmail.Contains(term));
            }

            if (causeId.HasValue && causeId.Value > 0)
            {
                query = query.Where(d => d.CauseId == causeId.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(d => d.Status == status.Value);
            }

            var donations = await query.OrderByDescending(d => d.DonatedAt).ToListAsync();

            var vm = new AdminDonationFilterViewModel
            {
                SearchTerm = searchTerm,
                CauseId = causeId,
                Status = status,
                Donations = donations,
                Causes = await _context.Causes.OrderBy(c => c.Title).ToListAsync(),
                FilteredTotalAmount = donations.Where(d => d.Status == DonationStatus.Successful).Sum(d => d.Amount)
            };

            return View(vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            var donation = await _context.Donations
                .Include(d => d.Cause)
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (donation == null) return NotFound();
            return View(donation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, DonationStatus status)
        {
            var donation = await _context.Donations.FindAsync(id);
            if (donation == null) return NotFound();

            donation.Status = status;
            donation.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Donation {donation.TransactionId} status updated to {status}.";
            return RedirectToAction(nameof(Index));
        }
    }
}
