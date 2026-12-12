using System.ComponentModel.DataAnnotations;

namespace GiveAid.Models
{
    public class SiteSetting
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string SettingKey { get; set; } = string.Empty;

        [Required]
        [StringLength(4000)]
        public string SettingValue { get; set; } = string.Empty;

        [Required]
        [StringLength(60)]
        public string SettingGroup { get; set; } = "General";

        [StringLength(200)]
        public string? Label { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
