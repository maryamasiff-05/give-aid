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
    public class GalleryController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileUploadService _uploadService;

        public GalleryController(ApplicationDbContext context, IFileUploadService uploadService)
        {
            _context = context;
            _uploadService = uploadService;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _context.Galleries
                .Include(g => g.Programme)
                .OrderByDescending(g => g.UploadedAt)
                .ToListAsync();
            return View(items);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var vm = new GalleryFormViewModel
            {
                AvailableProgrammes = await _context.Programmes.OrderBy(p => p.Title).ToListAsync()
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GalleryFormViewModel model)
        {
            if (model.ImageFile == null || model.ImageFile.Length == 0)
            {
                ModelState.AddModelError(nameof(model.ImageFile), "Please select an image file to upload.");
            }

            if (!ModelState.IsValid)
            {
                model.AvailableProgrammes = await _context.Programmes.OrderBy(p => p.Title).ToListAsync();
                return View(model);
            }

            var upload = await _uploadService.SaveImageAsync(model.ImageFile, "gallery");
            if (!upload.Success)
            {
                ModelState.AddModelError(nameof(model.ImageFile), upload.Error!);
                model.AvailableProgrammes = await _context.Programmes.OrderBy(p => p.Title).ToListAsync();
                return View(model);
            }

            var entry = new Gallery
            {
                Title = model.Title.Trim(),
                Description = model.Description?.Trim(),
                Category = model.Category.Trim(),
                ProgrammeId = model.ProgrammeId,
                ImageUrl = upload.FilePath ?? "/images/gallery/gallery-1.svg",
                UploadedAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Galleries.Add(entry);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Gallery image uploaded successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.Galleries.FindAsync(id);
            if (item == null) return NotFound();

            var vm = new GalleryFormViewModel
            {
                Id = item.Id,
                Title = item.Title,
                Description = item.Description,
                Category = item.Category,
                ProgrammeId = item.ProgrammeId,
                ExistingImageUrl = item.ImageUrl,
                AvailableProgrammes = await _context.Programmes.OrderBy(p => p.Title).ToListAsync()
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(GalleryFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.AvailableProgrammes = await _context.Programmes.OrderBy(p => p.Title).ToListAsync();
                return View(model);
            }

            var item = await _context.Galleries.FindAsync(model.Id);
            if (item == null) return NotFound();

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var upload = await _uploadService.SaveImageAsync(model.ImageFile, "gallery");
                if (!upload.Success)
                {
                    ModelState.AddModelError(nameof(model.ImageFile), upload.Error!);
                    model.AvailableProgrammes = await _context.Programmes.OrderBy(p => p.Title).ToListAsync();
                    return View(model);
                }
                _uploadService.DeleteFileIfLocal(item.ImageUrl);
                item.ImageUrl = upload.FilePath!;
            }

            item.Title = model.Title.Trim();
            item.Description = model.Description?.Trim();
            item.Category = model.Category.Trim();
            item.ProgrammeId = model.ProgrammeId;
            item.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Gallery entry \"{item.Title}\" updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Galleries.FindAsync(id);
            if (item == null) return NotFound();

            _uploadService.DeleteFileIfLocal(item.ImageUrl);
            _context.Galleries.Remove(item);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Gallery entry deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
