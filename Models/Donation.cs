using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GiveAid.Models
{
    public enum DonationStatus
    {
        Successful = 1,
        Pending = 2,
        Failed = 3
    }

    public enum PaymentMethodType
    {
        DebitCard = 1,
        CreditCard = 2
    }

    public class Donation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string TransactionId { get; set; } = string.Empty;

        public string? UserId { get; set; }

        [Required]
        public int CauseId { get; set; }

        [Required]
        [StringLength(120)]
        public string DonorName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string DonorEmail { get; set; } = string.Empty;

        [StringLength(30)]
        public string? DonorPhone { get; set; }

        [StringLength(250)]
        public string? DonorAddress { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(1, 10000000)]
        public decimal Amount { get; set; }

        [Required]
        public PaymentMethodType PaymentMethod { get; set; }

        /// <summary>
        /// Stores only the last 4 masked digits for receipt display. Full card numbers and CVV are never persisted.
        /// </summary>
        [StringLength(4)]
        public string? CardLastFour { get; set; }

        [StringLength(120)]
        public string? CardHolderName { get; set; }

        [Required]
        public DonationStatus Status { get; set; } = DonationStatus.Successful;

        [StringLength(500)]
        public string? Notes { get; set; }

        public DateTime DonatedAt { get; set; } = DateTime.UtcNow;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; }

        [ForeignKey(nameof(CauseId))]
        public Cause? Cause { get; set; }
    }
}
