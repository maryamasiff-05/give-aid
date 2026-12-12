using System.ComponentModel.DataAnnotations;

namespace GiveAid.Models
{
    public class FaqItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(80)]
        public string Category { get; set; } = "General";

        [Required]
        [StringLength(250)]
        public string Question { get; set; } = string.Empty;

        [Required]
        [StringLength(2000)]
        public string Answer { get; set; } = string.Empty;

        public int DisplayOrder { get; set; } = 1;
        public bool IsPublished { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
