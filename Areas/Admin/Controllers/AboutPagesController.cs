using GiveAid.Data;
using GiveAid.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AboutPagesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AboutPagesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var pages = await _context.AboutPages.OrderBy(a => a.DisplayOrder).ToListAsync();
            return View(pages);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new AboutPage());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AboutPage model)
        {
            if (!ModelState.IsValid) return View(model);

            model.Slug = model.Slug.Trim().ToLowerInvariant().Replace(" ", "-");
            model.CreatedAt = DateTime.UtcNow;
            model.UpdatedAt = DateTime.UtcNow;

            _context.AboutPages.Add(model);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"About page \"{model.Title}\" created.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var page = await _context.AboutPages.FindAsync(id);
            if (page == null) return NotFound();
            return View(page);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AboutPage model)
        {
            if (!ModelState.IsValid) return View(model);

            var page = await _context.AboutPages.FindAsync(model.Id);
            if (page == null) return NotFound();

            page.Title = model.Title.Trim();
            page.Subtitle = model.Subtitle?.Trim();
            page.Content = model.Content.Trim();
            page.BannerImageUrl = model.BannerImageUrl?.Trim();
            page.DisplayOrder = model.DisplayOrder;
            page.IsPublished = model.IsPublished;
            page.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"About Us page \"{page.Title}\" updated successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
