using GiveAid.Data;
using GiveAid.Models;
using GiveAid.Services;
using GiveAid.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PartnersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileUploadService _uploadService;

        public PartnersController(ApplicationDbContext context, IFileUploadService uploadService)
        {
            _context = context;
            _uploadService = uploadService;
        }

        public async Task<IActionResult> Index()
        {
            var partners = await _context.Partners.OrderByDescending(p => p.CreatedAt).ToListAsync();
            return View(partners);
        }

        public async Task<IActionResult> Details(int id)
        {
            var partner = await _context.Partners.FindAsync(id);
            if (partner == null) return NotFound();
            return View(partner);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new PartnerFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PartnerFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var upload = await _uploadService.SaveImageAsync(model.LogoFile, "partners");
            if (!upload.Success)
            {
                ModelState.AddModelError(nameof(model.LogoFile), upload.Error!);
                return View(model);
            }

            var partner = new Partner
            {
                Name = model.Name.Trim(),
                PartnerType = model.PartnerType.Trim(),
                WebsiteUrl = model.WebsiteUrl?.Trim(),
                ContactEmail = model.ContactEmail?.Trim(),
                Description = model.Description?.Trim(),
                IsActive = model.IsActive,
                LogoUrl = upload.FilePath ?? "/images/partners/veridian-bank.svg",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Partners.Add(partner);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Partner \"{partner.Name}\" added successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var partner = await _context.Partners.FindAsync(id);
            if (partner == null) return NotFound();

            var vm = new PartnerFormViewModel
            {
                Id = partner.Id,
                Name = partner.Name,
                PartnerType = partner.PartnerType,
                WebsiteUrl = partner.WebsiteUrl,
                ContactEmail = partner.ContactEmail,
                Description = partner.Description,
                IsActive = partner.IsActive,
                ExistingLogoUrl = partner.LogoUrl
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PartnerFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var partner = await _context.Partners.FindAsync(model.Id);
            if (partner == null) return NotFound();

            if (model.LogoFile != null && model.LogoFile.Length > 0)
            {
                var upload = await _uploadService.SaveImageAsync(model.LogoFile, "partners");
                if (!upload.Success)
                {
                    ModelState.AddModelError(nameof(model.LogoFile), upload.Error!);
                    return View(model);
                }
                _uploadService.DeleteFileIfLocal(partner.LogoUrl);
                partner.LogoUrl = upload.FilePath;
            }

            partner.Name = model.Name.Trim();
            partner.PartnerType = model.PartnerType.Trim();
            partner.WebsiteUrl = model.WebsiteUrl?.Trim();
            partner.ContactEmail = model.ContactEmail?.Trim();
            partner.Description = model.Description?.Trim();
            partner.IsActive = model.IsActive;
            partner.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Partner \"{partner.Name}\" updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var partner = await _context.Partners.FindAsync(id);
            if (partner == null) return NotFound();

            _uploadService.DeleteFileIfLocal(partner.LogoUrl);
            _context.Partners.Remove(partner);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Partner \"{partner.Name}\" removed.";
            return RedirectToAction(nameof(Index));
        }
    }
}
