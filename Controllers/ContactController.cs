using GiveAid.Data;
using GiveAid.Models;
using GiveAid.Services;
using GiveAid.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GiveAid.Controllers
{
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
            var vm = new ContactUsViewModel
            {
                ContactSettings = await _settingService.GetSettingsByGroupAsync("Contact")
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ContactUsViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.ContactSettings = await _settingService.GetSettingsByGroupAsync("Contact");
                return View(model);
            }

            var message = new ContactMessage
            {
                Name = model.Name.Trim(),
                Email = model.Email.Trim(),
                Phone = model.Phone?.Trim(),
                Subject = model.Subject.Trim(),
                Message = model.Message.Trim(),
                IsRead = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.ContactMessages.Add(message);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Thank you for contacting Give-AID! We have received your message and will respond shortly.";
            return RedirectToAction(nameof(Index));
        }
    }
}
