using System.ComponentModel.DataAnnotations;
using GiveAid.Models;

namespace GiveAid.ViewModels
{
    public class QuerySubmitViewModel
    {
        [Required(ErrorMessage = "Your name is required.")]
        [StringLength(120)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Your email is required.")]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Subject is required.")]
        [StringLength(200)]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please describe your question or request.")]
        [StringLength(2500)]
        public string Message { get; set; } = string.Empty;
    }

    public class HelpCentreViewModel
    {
        public List<FaqItem> Faqs { get; set; } = new();
        public Dictionary<string, string> ContactSettings { get; set; } = new();
        public QuerySubmitViewModel QueryForm { get; set; } = new();
    }

    public class ContactUsViewModel
    {
        [Required(ErrorMessage = "Your name is required.")]
        [StringLength(120)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Your email is required.")]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Phone]
        [StringLength(30)]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "Subject is required.")]
        [StringLength(200)]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Message is required.")]
        [StringLength(2500)]
        public string Message { get; set; } = string.Empty;

        public Dictionary<string, string> ContactSettings { get; set; } = new();
    }

    public class ProgrammeJoinViewModel
    {
        public Programme Programme { get; set; } = null!;
        public bool AlreadyJoined { get; set; }
        public int CurrentParticipantsCount { get; set; }

        [StringLength(500)]
        [Display(Name = "Why would you like to join or how can you help? (Optional)")]
        public string? InterestMessage { get; set; }
    }
}
