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
    public class ContactController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ISiteSettingService _settingService;

        public ContactController(ApplicationDbContext context, ISiteSettingService settingService)
        {
            _context = context;
            _settingService = settingService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var settings = await _settingService.GetSettingsByGroupAsync("Contact");
            ViewBag.SettingsForm = new ContactSettingsEditViewModel
            {
                Address = settings.GetValueOrDefault("Contact_Address", ""),
                Email = settings.GetValueOrDefault("Contact_Email", ""),
                Phone = settings.GetValueOrDefault("Contact_Phone", ""),
                Hours = settings.GetValueOrDefault("Contact_Hours", "")
            };

            var messages = await _context.ContactMessages
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();

            return View(messages);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateSettings(ContactSettingsEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill in all contact settings fields properly.";
                return RedirectToAction(nameof(Index));
            }

            await _settingService.UpsertSettingAsync("Contact_Address", model.Address.Trim(), "Contact", "Office Address");
            await _settingService.UpsertSettingAsync("Contact_Email", model.Email.Trim(), "Contact", "Support Email");
            await _settingService.UpsertSettingAsync("Contact_Phone", model.Phone.Trim(), "Contact", "Helpline Phone");
            await _settingService.UpsertSettingAsync("Contact_Hours", model.Hours.Trim(), "Contact", "Support Hours");

            TempData["SuccessMessage"] = "Contact information updated across the public website and Help Centre.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkRead(int id)
        {
            var msg = await _context.ContactMessages.FindAsync(id);
            if (msg == null) return NotFound();

            msg.IsRead = true;
            msg.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Message marked as read.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMessage(int id)
        {
            var msg = await _context.ContactMessages.FindAsync(id);
            if (msg == null) return NotFound();

            _context.ContactMessages.Remove(msg);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Contact message deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
