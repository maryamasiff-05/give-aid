using System.ComponentModel.DataAnnotations;

namespace GiveAid.Models
{
    public class Partner
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [StringLength(300)]
        public string? LogoUrl { get; set; }

        [StringLength(250)]
        public string? WebsiteUrl { get; set; }

        [Required]
        [StringLength(80)]
        public string PartnerType { get; set; } = "Corporate Partner";

        [StringLength(1000)]
        public string? Description { get; set; }

        [EmailAddress]
        [StringLength(150)]
        public string? ContactEmail { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
