using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace GiveAid.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(120)]
        public string FullName { get; set; } = string.Empty;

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

        [StringLength(300)]
        public string? ProfileImageUrl { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public AdminProfile? AdminProfile { get; set; }
        public ICollection<Donation> Donations { get; set; } = new List<Donation>();
        public ICollection<ProgrammeParticipant> ProgrammeParticipations { get; set; } = new List<ProgrammeParticipant>();
        public ICollection<Query> Queries { get; set; } = new List<Query>();
        public ICollection<QueryReply> QueryReplies { get; set; } = new List<QueryReply>();
        public ICollection<Invitation> Invitations { get; set; } = new List<Invitation>();
    }
}
