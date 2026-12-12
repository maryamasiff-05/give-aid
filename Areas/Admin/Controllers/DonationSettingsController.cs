using GiveAid.Data;
using GiveAid.Services;
using GiveAid.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DonationSettingsController : Controller
    {
        private readonly ISiteSettingService _settingService;
        private readonly ApplicationDbContext _context;

        public DonationSettingsController(ISiteSettingService settingService, ApplicationDbContext context)
        {
            _settingService = settingService;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var settings = await _settingService.GetSettingsByGroupAsync("Donation");
            var vm = new DonationSettingsEditViewModel
            {
                PageTitle = settings.GetValueOrDefault("Donation_PageTitle", "Fuel Verified Community Impact"),
                PageSubtitle = settings.GetValueOrDefault("Donation_PageSubtitle", ""),
                Instructions = settings.GetValueOrDefault("Donation_Instructions", ""),
                FeaturedLinkLabel = settings.GetValueOrDefault("Donation_FeaturedLinkLabel", "")
            };

            ViewBag.Causes = await _context.Causes.OrderBy(c => c.DisplayOrder).ToListAsync();
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(DonationSettingsEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Causes = await _context.Causes.OrderBy(c => c.DisplayOrder).ToListAsync();
                return View(model);
            }

            await _settingService.UpsertSettingAsync("Donation_PageTitle", model.PageTitle.Trim(), "Donation", "Donation Page Headline");
            await _settingService.UpsertSettingAsync("Donation_PageSubtitle", model.PageSubtitle.Trim(), "Donation", "Donation Page Subtitle");
            await _settingService.UpsertSettingAsync("Donation_Instructions", model.Instructions.Trim(), "Donation", "Donation Instructions");
            await _settingService.UpsertSettingAsync("Donation_FeaturedLinkLabel", model.FeaturedLinkLabel.Trim(), "Donation", "Campaign Highlight Banner");

            TempData["SuccessMessage"] = "Donation page content and instructions updated.";
            return RedirectToAction(nameof(Index));
        }
    }
}
