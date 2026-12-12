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
    public class CausesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileUploadService _uploadService;

        public CausesController(ApplicationDbContext context, IFileUploadService uploadService)
        {
            _context = context;
            _uploadService = uploadService;
        }

        public async Task<IActionResult> Index()
        {
            var causes = await _context.Causes
                .Include(c => c.Donations)
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();
            return View(causes);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CauseFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CauseFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var upload = await _uploadService.SaveImageAsync(model.ImageFile, "causes");
            if (!upload.Success)
            {
                ModelState.AddModelError(nameof(model.ImageFile), upload.Error!);
                return View(model);
            }

            var slug = string.IsNullOrWhiteSpace(model.Slug)
                ? GenerateSlug(model.Title)
                : GenerateSlug(model.Slug);

            var cause = new Cause
            {
                Title = model.Title.Trim(),
                Slug = slug,
                ShortDescription = model.ShortDescription.Trim(),
                Description = model.Description.Trim(),
                GoalAmount = model.GoalAmount,
                DisplayOrder = model.DisplayOrder,
                IsActive = model.IsActive,
                ImageUrl = upload.FilePath ?? "/images/causes/poverty-relief.svg",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Causes.Add(cause);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Cause \"{cause.Title}\" created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var cause = await _context.Causes.FindAsync(id);
            if (cause == null) return NotFound();

            var vm = new CauseFormViewModel
            {
                Id = cause.Id,
                Title = cause.Title,
                Slug = cause.Slug,
                ShortDescription = cause.ShortDescription,
                Description = cause.Description,
                GoalAmount = cause.GoalAmount,
                DisplayOrder = cause.DisplayOrder,
                IsActive = cause.IsActive,
                ExistingImageUrl = cause.ImageUrl
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CauseFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var cause = await _context.Causes.FindAsync(model.Id);
            if (cause == null) return NotFound();

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var upload = await _uploadService.SaveImageAsync(model.ImageFile, "causes");
                if (!upload.Success)
                {
                    ModelState.AddModelError(nameof(model.ImageFile), upload.Error!);
                    return View(model);
                }
                _uploadService.DeleteFileIfLocal(cause.ImageUrl);
                cause.ImageUrl = upload.FilePath;
            }

            cause.Title = model.Title.Trim();
            cause.Slug = string.IsNullOrWhiteSpace(model.Slug) ? GenerateSlug(model.Title) : GenerateSlug(model.Slug);
            cause.ShortDescription = model.ShortDescription.Trim();
            cause.Description = model.Description.Trim();
            cause.GoalAmount = model.GoalAmount;
            cause.DisplayOrder = model.DisplayOrder;
            cause.IsActive = model.IsActive;
            cause.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Cause \"{cause.Title}\" updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var cause = await _context.Causes.Include(c => c.Donations).FirstOrDefaultAsync(c => c.Id == id);
            if (cause == null) return NotFound();

            if (cause.Donations.Any())
            {
                TempData["ErrorMessage"] = $"Cannot delete \"{cause.Title}\" because it has existing donations. You can mark it inactive instead.";
                return RedirectToAction(nameof(Index));
            }

            _uploadService.DeleteFileIfLocal(cause.ImageUrl);
            _context.Causes.Remove(cause);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Cause \"{cause.Title}\" deleted.";
            return RedirectToAction(nameof(Index));
        }

        private static string GenerateSlug(string input)
        {
            var chars = input.ToLowerInvariant().Select(c => char.IsLetterOrDigit(c) ? c : '-').ToArray();
            return string.Join("-", new string(chars).Split('-', StringSplitOptions.RemoveEmptyEntries));
        }
    }
}
