using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GiveAid.Models
{
    public enum ParticipationStatus
    {
        Registered = 1,
        Approved = 2,
        Attended = 3,
        Cancelled = 4
    }

    public class ProgrammeParticipant
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProgrammeId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [StringLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [StringLength(30)]
        public string? Phone { get; set; }

        [StringLength(500)]
        public string? InterestMessage { get; set; }

        [Required]
        public ParticipationStatus Status { get; set; } = ParticipationStatus.Registered;

        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey(nameof(ProgrammeId))]
        public Programme? Programme { get; set; }

        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; }
    }
}
