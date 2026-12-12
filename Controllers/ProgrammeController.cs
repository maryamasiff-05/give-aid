using GiveAid.Data;
using GiveAid.Models;
using GiveAid.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Controllers
{
    public class ProgrammeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProgrammeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string? status)
        {
            var query = _context.Programmes
                .Include(p => p.NGO)
                .Include(p => p.Participants)
                .AsQueryable();

            if (string.Equals(status, "Upcoming", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(p => p.Status == ProgrammeStatus.Upcoming);
            }
            else if (string.Equals(status, "Completed", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(p => p.Status == ProgrammeStatus.Completed);
            }

            ViewBag.ActiveFilter = status ?? "All";
            var programmes = await query.OrderBy(p => p.Status).ThenBy(p => p.StartDate).ToListAsync();
            return View(programmes);
        }

        public async Task<IActionResult> Details(int id)
        {
            var programme = await _context.Programmes
                .Include(p => p.NGO)
                .Include(p => p.Participants)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (programme == null)
            {
                return NotFound();
            }

            bool alreadyJoined = false;
            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = _userManager.GetUserId(User);
                alreadyJoined = await _context.ProgrammeParticipants
                    .AnyAsync(pp => pp.ProgrammeId == id && pp.UserId == userId);
            }

            var vm = new ProgrammeJoinViewModel
            {
                Programme = programme,
                AlreadyJoined = alreadyJoined,
                CurrentParticipantsCount = programme.Participants.Count
            };

            return View(vm);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Join(int programmeId, string? interestMessage)
        {
            var programme = await _context.Programmes
                .Include(p => p.Participants)
                .FirstOrDefaultAsync(p => p.Id == programmeId);

            if (programme == null)
            {
                return NotFound();
            }

            if (programme.Status != ProgrammeStatus.Upcoming)
            {
                TempData["ErrorMessage"] = "This programme is already completed and no longer accepting participants.";
                return RedirectToAction(nameof(Details), new { id = programmeId });
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            // Prevent duplicate participation requests
            bool exists = await _context.ProgrammeParticipants
                .AnyAsync(pp => pp.ProgrammeId == programmeId && pp.UserId == user.Id);

            if (exists)
            {
                TempData["InfoMessage"] = "You have already registered to participate in this programme.";
                return RedirectToAction(nameof(Details), new { id = programmeId });
            }

            if (programme.Participants.Count >= programme.MaxParticipants)
            {
                TempData["ErrorMessage"] = "This programme has reached its maximum participant capacity.";
                return RedirectToAction(nameof(Details), new { id = programmeId });
            }

            var participation = new ProgrammeParticipant
            {
                ProgrammeId = programmeId,
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Phone = user.PhoneNumber,
                InterestMessage = interestMessage?.Trim(),
                Status = ParticipationStatus.Registered,
                JoinedAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.ProgrammeParticipants.Add(participation);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Thank you! You have successfully joined \"{programme.Title}\".";
            return RedirectToAction(nameof(Details), new { id = programmeId });
        }
    }
}
