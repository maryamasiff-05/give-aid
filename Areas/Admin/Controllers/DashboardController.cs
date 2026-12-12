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
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var successfulDonations = await _context.Donations
                .Include(d => d.Cause)
                .Where(d => d.Status == DonationStatus.Successful)
                .ToListAsync();

            var causeGroups = successfulDonations
                .GroupBy(d => d.Cause?.Title ?? "Other")
                .Select(g => new { Cause = g.Key, Total = g.Sum(x => x.Amount) })
                .OrderByDescending(x => x.Total)
                .ToList();

            var monthlyGroups = successfulDonations
                .GroupBy(d => new { d.DonatedAt.Year, d.DonatedAt.Month })
                .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                .Select(g => new
                {
                    Label = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"),
                    Total = g.Sum(x => x.Amount)
                })
                .ToList();

            var vm = new AdminDashboardViewModel
            {
                TotalUsers = await _userManager.Users.CountAsync(),
                TotalNGOs = await _context.NGOs.CountAsync(),
                TotalDonationsCount = await _context.Donations.CountAsync(),
                TotalProgrammes = await _context.Programmes.CountAsync(),
                TotalDonationAmount = successfulDonations.Sum(d => d.Amount),
                OpenQueriesCount = await _context.Queries.CountAsync(q => q.Status == QueryStatus.Open || q.Status == QueryStatus.InProgress),
                UnreadContactMessagesCount = await _context.ContactMessages.CountAsync(m => !m.IsRead),
                TotalPartners = await _context.Partners.CountAsync(),
                RecentDonations = await _context.Donations
                    .Include(d => d.Cause)
                    .OrderByDescending(d => d.DonatedAt)
                    .Take(6)
                    .ToListAsync(),
                RecentUsers = await _userManager.Users
                    .OrderByDescending(u => u.CreatedAt)
                    .Take(6)
                    .ToListAsync(),
                RecentQueries = await _context.Queries
                    .OrderByDescending(q => q.CreatedAt)
                    .Take(6)
                    .ToListAsync(),
                CauseLabels = causeGroups.Select(c => c.Cause).ToList(),
                CauseTotals = causeGroups.Select(c => c.Total).ToList(),
                MonthlyLabels = monthlyGroups.Select(m => m.Label).ToList(),
                MonthlyTotals = monthlyGroups.Select(m => m.Total).ToList()
            };

            return View(vm);
        }
    }
}
