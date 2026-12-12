using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GiveAid.Models
{
    public class Cause
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(120)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(140)]
        public string Slug { get; set; } = string.Empty;

        [StringLength(300)]
        public string? ImageUrl { get; set; }

        [Required]
        [StringLength(300)]
        public string ShortDescription { get; set; } = string.Empty;

        [Required]
        [StringLength(3000)]
        public string Description { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        [Range(100, 100000000)]
        public decimal GoalAmount { get; set; } = 25000m;

        public int DisplayOrder { get; set; } = 1;
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<Donation> Donations { get; set; } = new List<Donation>();
    }
}
