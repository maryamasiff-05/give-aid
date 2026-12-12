using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GiveAid.Models
{
    public class Invitation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string SenderUserId { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string FriendEmail { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string PersonalMessage { get; set; } = string.Empty;

        [StringLength(40)]
        public string Status { get; set; } = "Sent (Simulated)";

        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey(nameof(SenderUserId))]
        public ApplicationUser? SenderUser { get; set; }
    }
}
