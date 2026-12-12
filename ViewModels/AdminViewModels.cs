using System.ComponentModel.DataAnnotations;
using GiveAid.Models;
using Microsoft.AspNetCore.Http;

namespace GiveAid.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalNGOs { get; set; }
        public int TotalDonationsCount { get; set; }
        public int TotalProgrammes { get; set; }
        public decimal TotalDonationAmount { get; set; }
        public int OpenQueriesCount { get; set; }
        public int UnreadContactMessagesCount { get; set; }
        public int TotalPartners { get; set; }

        public List<Donation> RecentDonations { get; set; } = new();
        public List<ApplicationUser> RecentUsers { get; set; } = new();
        public List<Query> RecentQueries { get; set; } = new();

        // Chart Data
        public List<string> CauseLabels { get; set; } = new();
        public List<decimal> CauseTotals { get; set; } = new();
        public List<string> MonthlyLabels { get; set; } = new();
        public List<decimal> MonthlyTotals { get; set; } = new();
    }

    public class AdminDonationFilterViewModel
    {
        public string? SearchTerm { get; set; }
        public int? CauseId { get; set; }
        public DonationStatus? Status { get; set; }
        public List<Donation> Donations { get; set; } = new();
        public List<Cause> Causes { get; set; } = new();
        public decimal FilteredTotalAmount { get; set; }
    }

    public class CauseFormViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(120)]
        public string Title { get; set; } = string.Empty;

        [StringLength(140)]
        public string? Slug { get; set; }

        [Required]
        [StringLength(300)]
        [Display(Name = "Short Summary")]
        public string ShortDescription { get; set; } = string.Empty;

        [Required]
        [StringLength(3000)]
        public string Description { get; set; } = string.Empty;

        [Range(100, 100000000)]
        [Display(Name = "Goal Amount ($)")]
        public decimal GoalAmount { get; set; } = 25000m;

        [Display(Name = "Display Order")]
        public int DisplayOrder { get; set; } = 1;

        public bool IsActive { get; set; } = true;
        public string? ExistingImageUrl { get; set; }

        [Display(Name = "Upload Cause Image")]
        public IFormFile? ImageFile { get; set; }
    }

    public class NGOFormViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Mission { get; set; }

        [EmailAddress]
        [StringLength(150)]
        public string? Email { get; set; }

        [StringLength(30)]
        public string? Phone { get; set; }

        [StringLength(200)]
        public string? Website { get; set; }

        [StringLength(250)]
        public string? Address { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(100)]
        public string? Country { get; set; }

        [StringLength(80)]
        [Display(Name = "Registration Number")]
        public string? RegistrationNumber { get; set; }

        [Display(Name = "Featured on Homepage")]
        public bool IsFeatured { get; set; } = true;

        public bool IsActive { get; set; } = true;
        public string? ExistingLogoUrl { get; set; }

        [Display(Name = "Upload NGO Logo")]
        public IFormFile? LogoFile { get; set; }
    }

    public class PartnerFormViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(80)]
        [Display(Name = "Partner Type")]
        public string PartnerType { get; set; } = "Corporate Partner";

        [StringLength(250)]
        [Display(Name = "Website URL")]
        public string? WebsiteUrl { get; set; }

        [EmailAddress]
        [StringLength(150)]
        [Display(Name = "Contact Email")]
        public string? ContactEmail { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
        public string? ExistingLogoUrl { get; set; }

        [Display(Name = "Upload Partner Logo")]
        public IFormFile? LogoFile { get; set; }
    }

    public class ProgrammeFormViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(180)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(2500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; } = DateTime.Today.AddDays(14);

        [DataType(DataType.Date)]
        [Display(Name = "End Date (Optional)")]
        public DateTime? EndDate { get; set; }

        [Required]
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Organizing NGO")]
        public int NGOId { get; set; }

        [Required]
        public ProgrammeStatus Status { get; set; } = ProgrammeStatus.Upcoming;

        [Range(1, 50000)]
        [Display(Name = "Max Participants")]
        public int MaxParticipants { get; set; } = 100;

        [Range(0, 1000000)]
        [Display(Name = "Estimated People Helped")]
        public int PeopleHelpedCount { get; set; } = 250;

        public string? ExistingImageUrl { get; set; }

        [Display(Name = "Upload Programme Image")]
        public IFormFile? ImageFile { get; set; }

        public List<NGO> AvailableNGOs { get; set; } = new();
    }

    public class GalleryFormViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [StringLength(600)]
        public string? Description { get; set; }

        [Required]
        [StringLength(80)]
        public string Category { get; set; } = "Community";

        [Display(Name = "Related Programme (Optional)")]
        public int? ProgrammeId { get; set; }

        public string? ExistingImageUrl { get; set; }

        [Display(Name = "Upload Image")]
        public IFormFile? ImageFile { get; set; }

        public List<Programme> AvailableProgrammes { get; set; } = new();
    }

    public class AdminQueryReplyViewModel
    {
        public Query Query { get; set; } = null!;

        [Required(ErrorMessage = "Reply message is required.")]
        [StringLength(2500)]
        [Display(Name = "Admin Reply")]
        public string ReplyMessage { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Update Status")]
        public QueryStatus NewStatus { get; set; } = QueryStatus.Resolved;
    }

    public class ContactSettingsEditViewModel
    {
        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public string Hours { get; set; } = string.Empty;
    }

    public class DonationSettingsEditViewModel
    {
        [Required]
        [Display(Name = "Donation Page Headline")]
        public string PageTitle { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Donation Page Subtitle")]
        public string PageSubtitle { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Donation Instructions")]
        public string Instructions { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Campaign Highlight Banner")]
        public string FeaturedLinkLabel { get; set; } = string.Empty;
    }
}
