using GiveAid.Data;
using GiveAid.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class FaqsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FaqsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var faqs = await _context.FaqItems.OrderBy(f => f.DisplayOrder).ToListAsync();
            return View(faqs);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new FaqItem());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FaqItem model)
        {
            if (!ModelState.IsValid) return View(model);

            model.CreatedAt = DateTime.UtcNow;
            model.UpdatedAt = DateTime.UtcNow;
            _context.FaqItems.Add(model);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "FAQ item created.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var faq = await _context.FaqItems.FindAsync(id);
            if (faq == null) return NotFound();
            return View(faq);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(FaqItem model)
        {
            if (!ModelState.IsValid) return View(model);

            var faq = await _context.FaqItems.FindAsync(model.Id);
            if (faq == null) return NotFound();

            faq.Category = model.Category.Trim();
            faq.Question = model.Question.Trim();
            faq.Answer = model.Answer.Trim();
            faq.DisplayOrder = model.DisplayOrder;
            faq.IsPublished = model.IsPublished;
            faq.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "FAQ item updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var faq = await _context.FaqItems.FindAsync(id);
            if (faq == null) return NotFound();

            _context.FaqItems.Remove(faq);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "FAQ item deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
