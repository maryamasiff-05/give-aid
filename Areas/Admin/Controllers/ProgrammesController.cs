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
    public class ProgrammesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileUploadService _uploadService;

        public ProgrammesController(ApplicationDbContext context, IFileUploadService uploadService)
        {
            _context = context;
            _uploadService = uploadService;
        }

        public async Task<IActionResult> Index()
        {
            var programmes = await _context.Programmes
                .Include(p => p.NGO)
                .Include(p => p.Participants)
                .OrderByDescending(p => p.StartDate)
                .ToListAsync();
            return View(programmes);
        }

        public async Task<IActionResult> Participants(int id)
        {
            var prog = await _context.Programmes
                .Include(p => p.NGO)
                .Include(p => p.Participants)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (prog == null) return NotFound();
            return View(prog);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var vm = new ProgrammeFormViewModel
            {
                AvailableNGOs = await _context.NGOs.Where(n => n.IsActive).OrderBy(n => n.Name).ToListAsync()
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProgrammeFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.AvailableNGOs = await _context.NGOs.Where(n => n.IsActive).OrderBy(n => n.Name).ToListAsync();
                return View(model);
            }

            var upload = await _uploadService.SaveImageAsync(model.ImageFile, "programmes");
            if (!upload.Success)
            {
                ModelState.AddModelError(nameof(model.ImageFile), upload.Error!);
                model.AvailableNGOs = await _context.NGOs.Where(n => n.IsActive).OrderBy(n => n.Name).ToListAsync();
                return View(model);
            }

            var prog = new Programme
            {
                Title = model.Title.Trim(),
                Description = model.Description.Trim(),
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                Location = model.Location.Trim(),
                NGOId = model.NGOId,
                Status = model.Status,
                MaxParticipants = model.MaxParticipants,
                PeopleHelpedCount = model.PeopleHelpedCount,
                ImageUrl = upload.FilePath ?? "/images/programmes/winter-drive.svg",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Programmes.Add(prog);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Programme \"{prog.Title}\" created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var prog = await _context.Programmes.FindAsync(id);
            if (prog == null) return NotFound();

            var vm = new ProgrammeFormViewModel
            {
                Id = prog.Id,
                Title = prog.Title,
                Description = prog.Description,
                StartDate = prog.StartDate,
                EndDate = prog.EndDate,
                Location = prog.Location,
                NGOId = prog.NGOId,
                Status = prog.Status,
                MaxParticipants = prog.MaxParticipants,
                PeopleHelpedCount = prog.PeopleHelpedCount,
                ExistingImageUrl = prog.ImageUrl,
                AvailableNGOs = await _context.NGOs.Where(n => n.IsActive).OrderBy(n => n.Name).ToListAsync()
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProgrammeFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.AvailableNGOs = await _context.NGOs.Where(n => n.IsActive).OrderBy(n => n.Name).ToListAsync();
                return View(model);
            }

            var prog = await _context.Programmes.FindAsync(model.Id);
            if (prog == null) return NotFound();

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var upload = await _uploadService.SaveImageAsync(model.ImageFile, "programmes");
                if (!upload.Success)
                {
                    ModelState.AddModelError(nameof(model.ImageFile), upload.Error!);
                    model.AvailableNGOs = await _context.NGOs.Where(n => n.IsActive).OrderBy(n => n.Name).ToListAsync();
                    return View(model);
                }
                _uploadService.DeleteFileIfLocal(prog.ImageUrl);
                prog.ImageUrl = upload.FilePath;
            }

            prog.Title = model.Title.Trim();
            prog.Description = model.Description.Trim();
            prog.StartDate = model.StartDate;
            prog.EndDate = model.EndDate;
            prog.Location = model.Location.Trim();
            prog.NGOId = model.NGOId;
            prog.Status = model.Status;
            prog.MaxParticipants = model.MaxParticipants;
            prog.PeopleHelpedCount = model.PeopleHelpedCount;
            prog.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Programme \"{prog.Title}\" updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var prog = await _context.Programmes.FindAsync(id);
            if (prog == null) return NotFound();

            prog.Status = prog.Status == ProgrammeStatus.Upcoming ? ProgrammeStatus.Completed : ProgrammeStatus.Upcoming;
            prog.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Programme \"{prog.Title}\" marked as {prog.Status}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var prog = await _context.Programmes.FindAsync(id);
            if (prog == null) return NotFound();

            _uploadService.DeleteFileIfLocal(prog.ImageUrl);
            _context.Programmes.Remove(prog);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Programme \"{prog.Title}\" deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
