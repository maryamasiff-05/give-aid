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
    public class NGOsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileUploadService _uploadService;

        public NGOsController(ApplicationDbContext context, IFileUploadService uploadService)
        {
            _context = context;
            _uploadService = uploadService;
        }

        public async Task<IActionResult> Index()
        {
            var ngos = await _context.NGOs
                .Include(n => n.Programmes)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
            return View(ngos);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new NGOFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NGOFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var upload = await _uploadService.SaveImageAsync(model.LogoFile, "ngos");
            if (!upload.Success)
            {
                ModelState.AddModelError(nameof(model.LogoFile), upload.Error!);
                return View(model);
            }

            var ngo = new NGO
            {
                Name = model.Name.Trim(),
                Description = model.Description.Trim(),
                Mission = model.Mission?.Trim(),
                Email = model.Email?.Trim(),
                Phone = model.Phone?.Trim(),
                Website = model.Website?.Trim(),
                Address = model.Address?.Trim(),
                City = model.City?.Trim(),
                Country = model.Country?.Trim(),
                RegistrationNumber = model.RegistrationNumber?.Trim(),
                IsFeatured = model.IsFeatured,
                IsActive = model.IsActive,
                LogoUrl = upload.FilePath ?? "/images/ngos/horizon-care.svg",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.NGOs.Add(ngo);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"NGO \"{ngo.Name}\" added successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var ngo = await _context.NGOs.FindAsync(id);
            if (ngo == null) return NotFound();

            var vm = new NGOFormViewModel
            {
                Id = ngo.Id,
                Name = ngo.Name,
                Description = ngo.Description,
                Mission = ngo.Mission,
                Email = ngo.Email,
                Phone = ngo.Phone,
                Website = ngo.Website,
                Address = ngo.Address,
                City = ngo.City,
                Country = ngo.Country,
                RegistrationNumber = ngo.RegistrationNumber,
                IsFeatured = ngo.IsFeatured,
                IsActive = ngo.IsActive,
                ExistingLogoUrl = ngo.LogoUrl
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(NGOFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var ngo = await _context.NGOs.FindAsync(model.Id);
            if (ngo == null) return NotFound();

            if (model.LogoFile != null && model.LogoFile.Length > 0)
            {
                var upload = await _uploadService.SaveImageAsync(model.LogoFile, "ngos");
                if (!upload.Success)
                {
                    ModelState.AddModelError(nameof(model.LogoFile), upload.Error!);
                    return View(model);
                }
                _uploadService.DeleteFileIfLocal(ngo.LogoUrl);
                ngo.LogoUrl = upload.FilePath;
            }

            ngo.Name = model.Name.Trim();
            ngo.Description = model.Description.Trim();
            ngo.Mission = model.Mission?.Trim();
            ngo.Email = model.Email?.Trim();
            ngo.Phone = model.Phone?.Trim();
            ngo.Website = model.Website?.Trim();
            ngo.Address = model.Address?.Trim();
            ngo.City = model.City?.Trim();
            ngo.Country = model.Country?.Trim();
            ngo.RegistrationNumber = model.RegistrationNumber?.Trim();
            ngo.IsFeatured = model.IsFeatured;
            ngo.IsActive = model.IsActive;
            ngo.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"NGO \"{ngo.Name}\" updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var ngo = await _context.NGOs.Include(n => n.Programmes).FirstOrDefaultAsync(n => n.Id == id);
            if (ngo == null) return NotFound();

            if (ngo.Programmes.Any())
            {
                TempData["ErrorMessage"] = $"Cannot delete \"{ngo.Name}\" while it has linked programmes. Remove or reassign its programmes first.";
                return RedirectToAction(nameof(Index));
            }

            _uploadService.DeleteFileIfLocal(ngo.LogoUrl);
            _context.NGOs.Remove(ngo);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"NGO \"{ngo.Name}\" deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
