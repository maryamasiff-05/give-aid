using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GiveAid.Models
{
    public enum ProgrammeStatus
    {
        Upcoming = 1,
        Completed = 2
    }

    public class Programme
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(180)]
        public string Title { get; set; } = string.Empty;

        [StringLength(300)]
        public string? ImageUrl { get; set; }

        [Required]
        [StringLength(2500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [Required]
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;

        [Required]
        public int NGOId { get; set; }

        [Required]
        public ProgrammeStatus Status { get; set; } = ProgrammeStatus.Upcoming;

        [Range(1, 50000)]
        public int MaxParticipants { get; set; } = 100;

        [Range(0, 1000000)]
        public int PeopleHelpedCount { get; set; } = 250;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey(nameof(NGOId))]
        public NGO? NGO { get; set; }

        public ICollection<ProgrammeParticipant> Participants { get; set; } = new List<ProgrammeParticipant>();
        public ICollection<Gallery> GalleryItems { get; set; } = new List<Gallery>();
    }
}
