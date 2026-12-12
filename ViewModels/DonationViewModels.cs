using System.ComponentModel.DataAnnotations;
using GiveAid.Models;

namespace GiveAid.ViewModels
{
    public class DonationCreateViewModel
    {
        [Required(ErrorMessage = "Please select a donation cause.")]
        [Display(Name = "Donation Cause")]
        public int CauseId { get; set; }

        [Required(ErrorMessage = "Please enter a donation amount.")]
        [Range(5, 1000000, ErrorMessage = "Donation amount must be between $5 and $1,000,000.")]
        [Display(Name = "Donation Amount ($)")]
        public decimal Amount { get; set; } = 50m;

        [Required(ErrorMessage = "Donor Full Name is required.")]
        [StringLength(120)]
        [Display(Name = "Full Name")]
        public string DonorName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Donor Email is required.")]
        [EmailAddress]
        [StringLength(150)]
        [Display(Name = "Email Address")]
        public string DonorEmail { get; set; } = string.Empty;

        [Phone]
        [StringLength(30)]
        [Display(Name = "Phone Number")]
        public string? DonorPhone { get; set; }

        [StringLength(250)]
        [Display(Name = "Address")]
        public string? DonorAddress { get; set; }

        [Required(ErrorMessage = "Please select a payment method.")]
        [Display(Name = "Payment Method")]
        public PaymentMethodType PaymentMethod { get; set; } = PaymentMethodType.CreditCard;

        [Required(ErrorMessage = "Cardholder Name is required for simulated payment.")]
        [StringLength(120)]
        [Display(Name = "Name on Card (Simulated)")]
        public string CardHolderName { get; set; } = string.Empty;

        /// <summary>
        /// Academic demo only: validated in-memory and masked to last 4 digits. Never persisted to SQL Server.
        /// </summary>
        [Required(ErrorMessage = "Please enter a 16-digit dummy card number for simulation.")]
        [RegularExpression(@"^[\d\s\-]{13,19}$", ErrorMessage = "Enter a valid 16-digit simulated card number.")]
        [Display(Name = "Dummy Card Number (Simulated — Not Stored)")]
        public string SimulatedCardNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Expiry date (MM/YY) is required.")]
        [RegularExpression(@"^(0[1-9]|1[0-2])\/\d{2}$", ErrorMessage = "Use MM/YY format (e.g., 08/29).")]
        [Display(Name = "Expiry (MM/YY)")]
        public string CardExpiry { get; set; } = string.Empty;

        [Required(ErrorMessage = "3-4 digit CVV is required for simulation.")]
        [RegularExpression(@"^\d{3,4}$", ErrorMessage = "CVV must be 3 or 4 digits.")]
        [Display(Name = "CVV (Simulated — Not Stored)")]
        public string SimulatedCvv { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Dedication / Note (Optional)")]
        public string? Notes { get; set; }

        public string? CauseTitle { get; set; }

        // Dropdown and page content populated by controller
        public List<Cause> AvailableCauses { get; set; } = new();
        public Dictionary<string, string> PageSettings { get; set; } = new();
    }

    public class DonationReceiptViewModel
    {
        public Donation Donation { get; set; } = null!;
        public string CauseTitle { get; set; } = string.Empty;
        public string OrganizationAddress { get; set; } = string.Empty;
        public string OrganizationEmail { get; set; } = string.Empty;
    }
}
