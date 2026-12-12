using System.ComponentModel.DataAnnotations;
using GiveAid.Models;

namespace GiveAid.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Full Name is required.")]
        [StringLength(120)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email Address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone Number is required.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [StringLength(30)]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm your password.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Password and confirmation password do not match.")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(250)]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required.")]
        [StringLength(80)]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Country is required.")]
        [StringLength(80)]
        public string Country { get; set; } = string.Empty;

        [Required(ErrorMessage = "Profession is required.")]
        [StringLength(100)]
        public string Profession { get; set; } = string.Empty;

        [StringLength(30)]
        public string? Gender { get; set; }
    }

    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email Address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Login As")]
        public string LoginRole { get; set; } = "User";

        [Display(Name = "Remember me")]
        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }

    public class AdminLoginViewModel
    {
        [Required(ErrorMessage = "Admin Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [Display(Name = "Administrator Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Keep me signed in")]
        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }

    public class UserDashboardViewModel
    {
        public ApplicationUser User { get; set; } = null!;
        public decimal TotalDonatedAmount { get; set; }
        public int TotalDonationsCount { get; set; }
        public List<Donation> Donations { get; set; } = new();
        public List<ProgrammeParticipant> JoinedProgrammes { get; set; } = new();
        public List<Query> Queries { get; set; } = new();
        public List<Invitation> Invitations { get; set; } = new();
        public ProfileSettingsViewModel ProfileForm { get; set; } = new();
        public InviteFriendViewModel InviteForm { get; set; } = new();
        public QuerySubmitViewModel QueryForm { get; set; } = new();
    }

    public class ProfileSettingsViewModel
    {
        [Required]
        [StringLength(120)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [Phone]
        [StringLength(30)]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Address { get; set; }

        [StringLength(80)]
        public string? City { get; set; }

        [StringLength(80)]
        public string? Country { get; set; }

        [StringLength(100)]
        public string? Profession { get; set; }

        [StringLength(30)]
        public string? Gender { get; set; }
    }

    public class InviteFriendViewModel
    {
        [Required(ErrorMessage = "Friend's email address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [Display(Name = "Friend's Email Address")]
        public string FriendEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please write a personal invitation message.")]
        [StringLength(1000)]
        [Display(Name = "Personal Invitation Message")]
        public string PersonalMessage { get; set; } = "Join me on Give-AID to support verified NGOs, meaningful causes, and community programmes!";
    }
}
