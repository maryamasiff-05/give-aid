using System.Diagnostics;
using GiveAid.Data;
using GiveAid.Models;
using GiveAid.Services;
using GiveAid.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ISiteSettingService _settingService;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(
            ApplicationDbContext context,
            ISiteSettingService settingService,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _settingService = settingService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var causes = await _context.Causes
                .Where(c => c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();

            var causeTotals = await _context.Donations
                .Where(d => d.Status == DonationStatus.Successful)
                .GroupBy(d => d.CauseId)
                .Select(g => new { CauseId = g.Key, Total = g.Sum(d => d.Amount) })
                .ToDictionaryAsync(x => x.CauseId, x => x.Total);

            var upcomingProgrammes = await _context.Programmes
                .Include(p => p.NGO)
                .Where(p => p.Status == ProgrammeStatus.Upcoming)
                .OrderBy(p => p.StartDate)
                .Take(4)
                .ToListAsync();

            var featuredNgos = await _context.NGOs
                .Where(n => n.IsActive && n.IsFeatured)
                .OrderBy(n => n.Id)
                .Take(4)
                .ToListAsync();

            var partners = await _context.Partners
                .Where(p => p.IsActive)
                .OrderBy(p => p.Id)
                .ToListAsync();

            var galleryItems = await _context.Galleries
                .OrderByDescending(g => g.UploadedAt)
                .Take(6)
                .ToListAsync();

            var successfulDonations = await _context.Donations
                .Where(d => d.Status == DonationStatus.Successful)
                .ToListAsync();

            var peopleHelped = await _context.Programmes.SumAsync(p => (int?)p.PeopleHelpedCount) ?? 0;

            var model = new HomeViewModel
            {
                Causes = causes,
                CauseRaisedAmounts = causeTotals,
                UpcomingProgrammes = upcomingProgrammes,
                FeaturedNGOs = featuredNgos,
                Partners = partners,
                GalleryItems = galleryItems,
                TotalDonationsAmount = successfulDonations.Sum(d => d.Amount),
                TotalDonationsCount = successfulDonations.Count,
                RegisteredNGOsCount = await _context.NGOs.CountAsync(n => n.IsActive),
                PeopleHelpedCount = peopleHelped,
                ProgrammesConductedCount = await _context.Programmes.CountAsync()
            };

            return View(model);
        }

        public async Task<IActionResult> About(string slug = "read-about-us")
        {
            var allPages = await _context.AboutPages
                .Where(a => a.IsPublished)
                .OrderBy(a => a.DisplayOrder)
                .ToListAsync();

            var currentPage = allPages.FirstOrDefault(a => a.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase))
                              ?? allPages.FirstOrDefault();

            if (currentPage == null)
            {
                return NotFound();
            }

            ViewBag.AboutPages = allPages;
            return View(currentPage);
        }

        public async Task<IActionResult> Partners()
        {
            var partners = await _context.Partners
                .Where(p => p.IsActive)
                .OrderBy(p => p.Name)
                .ToListAsync();

            return View(partners);
        }

        [HttpGet]
        public async Task<IActionResult> HelpCentre()
        {
            var faqs = await _context.FaqItems
                .Where(f => f.IsPublished)
                .OrderBy(f => f.DisplayOrder)
                .ToListAsync();

            var contactSettings = await _settingService.GetSettingsByGroupAsync("Contact");
            var queryForm = new QuerySubmitViewModel();

            if (User.Identity?.IsAuthenticated == true)
            {
                var currentUser = await _userManager.GetUserAsync(User);
                if (currentUser != null)
                {
                    queryForm.Name = currentUser.FullName;
                    queryForm.Email = currentUser.Email ?? string.Empty;
                }
            }

            var vm = new HelpCentreViewModel
            {
                Faqs = faqs,
                ContactSettings = contactSettings,
                QueryForm = queryForm
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitHelpQuery(HelpCentreViewModel vm)
        {
            var model = vm.QueryForm;
            if (!ModelState.IsValid)
            {
                vm.Faqs = await _context.FaqItems.Where(f => f.IsPublished).OrderBy(f => f.DisplayOrder).ToListAsync();
                vm.ContactSettings = await _settingService.GetSettingsByGroupAsync("Contact");
                TempData["ErrorMessage"] = "Please complete all required query fields accurately.";
                return View("HelpCentre", vm);
            }

            string? userId = null;
            if (User.Identity?.IsAuthenticated == true)
            {
                userId = _userManager.GetUserId(User);
            }

            var query = new Query
            {
                UserId = userId,
                Name = model.Name.Trim(),
                Email = model.Email.Trim(),
                Subject = model.Subject.Trim(),
                Message = model.Message.Trim(),
                Status = QueryStatus.Open,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Queries.Add(query);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Your query has been submitted! Our support team will review and reply shortly.";
            return RedirectToAction(nameof(HelpCentre));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
