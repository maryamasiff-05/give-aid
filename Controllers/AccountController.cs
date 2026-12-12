using GiveAid.Data;
using GiveAid.Models;
using GiveAid.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ApplicationDbContext _context;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return User.IsInRole("Admin")
                    ? RedirectToAction("Index", "Dashboard", new { area = "Admin" })
                    : RedirectToAction(nameof(Dashboard));
            }
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existingUser = await _userManager.FindByEmailAsync(model.Email.Trim());
            if (existingUser != null)
            {
                ModelState.AddModelError(nameof(model.Email), "An account with this email address already exists.");
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email.Trim(),
                Email = model.Email.Trim(),
                FullName = model.FullName.Trim(),
                PhoneNumber = model.PhoneNumber.Trim(),
                Address = model.Address.Trim(),
                City = model.City.Trim(),
                Country = model.Country.Trim(),
                Profession = model.Profession.Trim(),
                Gender = string.IsNullOrWhiteSpace(model.Gender) ? null : model.Gender.Trim(),
                EmailConfirmed = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, "User");
            await _signInManager.SignInAsync(user, isPersistent: false);

            TempData["SuccessMessage"] = $"Welcome to Give-AID, {user.FullName}! Your member account is ready.";
            return RedirectToAction(nameof(Dashboard));
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null, string? role = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return User.IsInRole("Admin")
                    ? RedirectToAction("Index", "Dashboard", new { area = "Admin" })
                    : RedirectToAction(nameof(Dashboard));
            }

            var vm = new LoginViewModel
            {
                ReturnUrl = returnUrl,
                LoginRole = string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase) ? "Admin" : "User"
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email.Trim());
            if (user == null || !user.IsActive)
            {
                ModelState.AddModelError(string.Empty, "Invalid email address or password.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                user.UserName!,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Invalid email address or password.");
                return View(model);
            }

            bool isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
            bool isMember = await _userManager.IsInRoleAsync(user, "User");

            // Role-based login verification
            if (string.Equals(model.LoginRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                if (!isAdmin)
                {
                    await _signInManager.SignOutAsync();
                    ModelState.AddModelError(string.Empty, "This account does not have Administrator privileges. Please switch to Member Login.");
                    return View(model);
                }

                // Update last login timestamp on AdminProfile if present
                var adminProfile = await _context.Admins.FirstOrDefaultAsync(a => a.UserId == user.Id);
                if (adminProfile != null)
                {
                    adminProfile.LastLoginAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                }

                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                {
                    return Redirect(model.ReturnUrl);
                }
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            }

            // Standard Member login selected
            if (!isMember && isAdmin)
            {
                await _signInManager.SignOutAsync();
                ModelState.AddModelError(string.Empty, "Administrator accounts must sign in using the Administrator Login tab.");
                return View(model);
            }

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            return RedirectToAction(nameof(Dashboard));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            TempData["InfoMessage"] = "You have been signed out safely.";
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            var vm = await BuildUserDashboardViewModelAsync(user);
            return View(vm);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile([Bind(Prefix = "ProfileForm")] ProfileSettingsViewModel form)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            if (!ModelState.IsValid)
            {
                var vm = await BuildUserDashboardViewModelAsync(user);
                vm.ProfileForm = form;
                TempData["ErrorMessage"] = "Please correct the highlighted profile fields.";
                return View("Dashboard", vm);
            }

            user.FullName = form.FullName.Trim();
            user.PhoneNumber = form.PhoneNumber.Trim();
            user.Address = form.Address?.Trim();
            user.City = form.City?.Trim();
            user.Country = form.Country?.Trim();
            user.Profession = form.Profession?.Trim();
            user.Gender = form.Gender?.Trim();
            user.UpdatedAt = DateTime.UtcNow;

            var updateResult = await _userManager.UpdateAsync(user);
            if (updateResult.Succeeded)
            {
                TempData["SuccessMessage"] = "Your profile settings have been updated.";
            }
            else
            {
                TempData["ErrorMessage"] = "Unable to update profile settings.";
            }

            return RedirectToAction(nameof(Dashboard));
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> InviteFriend([Bind(Prefix = "InviteForm")] InviteFriendViewModel form)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            if (!ModelState.IsValid)
            {
                var vm = await BuildUserDashboardViewModelAsync(user);
                vm.InviteForm = form;
                TempData["ErrorMessage"] = "Please enter a valid email address and message to invite a friend.";
                return View("Dashboard", vm);
            }

            var invitation = new Invitation
            {
                SenderUserId = user.Id,
                FriendEmail = form.FriendEmail.Trim(),
                PersonalMessage = form.PersonalMessage.Trim(),
                Status = "Sent (Simulated)",
                SentAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Invitations.Add(invitation);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Invitation recorded and simulated email sent to {invitation.FriendEmail}!";
            return RedirectToAction(nameof(Dashboard));
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitQuery([Bind(Prefix = "QueryForm")] QuerySubmitViewModel form)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            if (!ModelState.IsValid)
            {
                var vm = await BuildUserDashboardViewModelAsync(user);
                vm.QueryForm = form;
                TempData["ErrorMessage"] = "Please complete all fields to submit your query.";
                return View("Dashboard", vm);
            }

            var query = new Query
            {
                UserId = user.Id,
                Name = form.Name.Trim(),
                Email = form.Email.Trim(),
                Subject = form.Subject.Trim(),
                Message = form.Message.Trim(),
                Status = QueryStatus.Open,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Queries.Add(query);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Your query has been sent to our administrators. You can track replies right here.";
            return RedirectToAction(nameof(Dashboard));
        }

        private async Task<UserDashboardViewModel> BuildUserDashboardViewModelAsync(ApplicationUser user)
        {
            var donations = await _context.Donations
                .Include(d => d.Cause)
                .Where(d => d.UserId == user.Id)
                .OrderByDescending(d => d.DonatedAt)
                .ToListAsync();

            var joinedProgrammes = await _context.ProgrammeParticipants
                .Include(pp => pp.Programme)
                    .ThenInclude(p => p!.NGO)
                .Where(pp => pp.UserId == user.Id)
                .OrderByDescending(pp => pp.JoinedAt)
                .ToListAsync();

            var queries = await _context.Queries
                .Include(q => q.Replies)
                    .ThenInclude(r => r.AdminUser)
                .Where(q => q.UserId == user.Id || q.Email == user.Email)
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            var invitations = await _context.Invitations
                .Where(i => i.SenderUserId == user.Id)
                .OrderByDescending(i => i.SentAt)
                .ToListAsync();

            var successfulDonations = donations.Where(d => d.Status == DonationStatus.Successful).ToList();

            return new UserDashboardViewModel
            {
                User = user,
                TotalDonatedAmount = successfulDonations.Sum(d => d.Amount),
                TotalDonationsCount = donations.Count,
                Donations = donations,
                JoinedProgrammes = joinedProgrammes,
                Queries = queries,
                Invitations = invitations,
                ProfileForm = new ProfileSettingsViewModel
                {
                    FullName = user.FullName,
                    PhoneNumber = user.PhoneNumber ?? string.Empty,
                    Address = user.Address,
                    City = user.City,
                    Country = user.Country,
                    Profession = user.Profession,
                    Gender = user.Gender
                },
                InviteForm = new InviteFriendViewModel(),
                QueryForm = new QuerySubmitViewModel
                {
                    Name = user.FullName,
                    Email = user.Email ?? string.Empty
                }
            };
        }
    }
}
