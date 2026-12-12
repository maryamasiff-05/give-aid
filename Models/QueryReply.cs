using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GiveAid.Models
{
    public class QueryReply
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int QueryId { get; set; }

        [Required]
        public string AdminUserId { get; set; } = string.Empty;

        [Required]
        [StringLength(2500)]
        public string ReplyMessage { get; set; } = string.Empty;

        public DateTime RepliedAt { get; set; } = DateTime.UtcNow;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey(nameof(QueryId))]
        public Query? Query { get; set; }

        [ForeignKey(nameof(AdminUserId))]
        public ApplicationUser? AdminUser { get; set; }
    }
}
