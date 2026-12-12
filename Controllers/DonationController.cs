using GiveAid.Data;
using GiveAid.Models;
using GiveAid.Services;
using GiveAid.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Controllers
{
    public class DonationController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ISiteSettingService _settingService;

        public DonationController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ISiteSettingService settingService)
        {
            _context = context;
            _userManager = userManager;
            _settingService = settingService;
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? causeId)
        {
            var causes = await _context.Causes
                .Where(c => c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();

            var vm = new DonationCreateViewModel
            {
                CauseId = causeId ?? (causes.FirstOrDefault()?.Id ?? 0),
                Amount = 50m,
                AvailableCauses = causes,
                PageSettings = await _settingService.GetSettingsByGroupAsync("Donation")
            };

            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    vm.DonorName = user.FullName;
                    vm.DonorEmail = user.Email ?? string.Empty;
                    vm.DonorPhone = user.PhoneNumber;
                    vm.DonorAddress = string.Join(", ", new[] { user.Address, user.City, user.Country }.Where(s => !string.IsNullOrWhiteSpace(s)));
                    vm.CardHolderName = user.FullName;
                }
            }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Review(DonationCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.AvailableCauses = await _context.Causes.Where(c => c.IsActive).OrderBy(c => c.DisplayOrder).ToListAsync();
                model.PageSettings = await _settingService.GetSettingsByGroupAsync("Donation");
                return View("Create", model);
            }

            var cause = await _context.Causes.FirstOrDefaultAsync(c => c.Id == model.CauseId && c.IsActive);
            if (cause == null)
            {
                ModelState.AddModelError(nameof(model.CauseId), "Selected cause was not found.");
                model.AvailableCauses = await _context.Causes.Where(c => c.IsActive).OrderBy(c => c.DisplayOrder).ToListAsync();
                model.PageSettings = await _settingService.GetSettingsByGroupAsync("Donation");
                return View("Create", model);
            }

            model.CauseTitle = cause.Title;

            // Mask card number immediately — never forward raw card number or CVV to SQL Server
            var digitsOnly = new string(model.SimulatedCardNumber.Where(char.IsDigit).ToArray());
            if (digitsOnly.Length < 13 || digitsOnly.Length > 19)
            {
                ModelState.AddModelError(nameof(model.SimulatedCardNumber), "Please enter a valid 13-19 digit simulated card number.");
                model.AvailableCauses = await _context.Causes.Where(c => c.IsActive).OrderBy(c => c.DisplayOrder).ToListAsync();
                model.PageSettings = await _settingService.GetSettingsByGroupAsync("Donation");
                return View("Create", model);
            }

            ViewBag.MaskedCard = $"**** **** **** {digitsOnly[^4..]}";
            ViewBag.CardLastFour = digitsOnly[^4..];
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm(
            int causeId,
            decimal amount,
            string donorName,
            string donorEmail,
            string? donorPhone,
            string? donorAddress,
            PaymentMethodType paymentMethod,
            string cardHolderName,
            string cardLastFour,
            string? notes)
        {
            var cause = await _context.Causes.FirstOrDefaultAsync(c => c.Id == causeId && c.IsActive);
            if (cause == null || amount < 5 || string.IsNullOrWhiteSpace(donorName) || string.IsNullOrWhiteSpace(donorEmail))
            {
                TempData["ErrorMessage"] = "Invalid donation details. Please review and try again.";
                return RedirectToAction(nameof(Create), new { causeId });
            }

            string? userId = null;
            if (User.Identity?.IsAuthenticated == true)
            {
                userId = _userManager.GetUserId(User);
            }

            // Generate unique transaction ID
            var uniqueSuffix = Random.Shared.Next(10000, 99999);
            var transactionId = $"GA-{DateTime.UtcNow:yyyyMMdd}-{uniqueSuffix}";
            while (await _context.Donations.AnyAsync(d => d.TransactionId == transactionId))
            {
                uniqueSuffix = Random.Shared.Next(10000, 99999);
                transactionId = $"GA-{DateTime.UtcNow:yyyyMMdd}-{uniqueSuffix}";
            }

            var safeLastFour = new string((cardLastFour ?? "0000").Where(char.IsDigit).ToArray());
            if (safeLastFour.Length > 4) safeLastFour = safeLastFour[^4..];
            if (safeLastFour.Length == 0) safeLastFour = "0000";

            var donation = new Donation
            {
                TransactionId = transactionId,
                UserId = userId,
                CauseId = causeId,
                DonorName = donorName.Trim(),
                DonorEmail = donorEmail.Trim(),
                DonorPhone = donorPhone?.Trim(),
                DonorAddress = donorAddress?.Trim(),
                Amount = amount,
                PaymentMethod = paymentMethod,
                CardLastFour = safeLastFour,
                CardHolderName = cardHolderName?.Trim(),
                Status = DonationStatus.Successful,
                Notes = notes?.Trim(),
                DonatedAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Donations.Add(donation);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Thank you, {donation.DonorName}! Your donation of ${donation.Amount:N2} was processed (Transaction ID: {donation.TransactionId}).";
            return RedirectToAction(nameof(Receipt), new { id = donation.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Receipt(int id)
        {
            var donation = await _context.Donations
                .Include(d => d.Cause)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (donation == null)
            {
                return NotFound();
            }

            var contactSettings = await _settingService.GetSettingsByGroupAsync("Contact");

            var vm = new DonationReceiptViewModel
            {
                Donation = donation,
                CauseTitle = donation.Cause?.Title ?? "General Relief",
                OrganizationAddress = contactSettings.GetValueOrDefault("Contact_Address", "450 Solidarity Avenue, Suite 300, Chicago, IL 60601"),
                OrganizationEmail = contactSettings.GetValueOrDefault("Contact_Email", "support@giveaid.org")
            };

            return View(vm);
        }
    }
}
