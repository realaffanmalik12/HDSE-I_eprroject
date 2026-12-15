using NGO.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NGO.Models
{
    public class Donation
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Donation amount is required.")]
        [Range(1, 10000000, ErrorMessage = "Amount must be between 1 and 10,000,000.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Please enter your name.")]
        [StringLength(120, MinimumLength = 2)]
        [Display(Name = "Your name")]
        public string DonorName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your email address.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(256)]
        [Display(Name = "Email address")]
        public string DonorEmail { get; set; } = string.Empty;

        [Required]
        [StringLength(64)]
        [Display(Name = "Transaction Reference")]
        public string TransactionReference { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Submitted";

        [StringLength(300)]
        public string? Notes { get; set; }

        [StringLength(30)]
        [Display(Name = "Card brand")]
        public string? CardBrand { get; set; }

        [StringLength(4)]
        [Display(Name = "Card last 4 digits")]
        public string? CardLast4 { get; set; }

        public DateTime DonatedAt { get; set; } = DateTime.UtcNow;

        // Foreign keys
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a donation cause.")]
        [Display(Name = "Cause")]
        public int DonationCauseId { get; set; }

        // Navigation properties are null until explicitly loaded; required foreign keys enforce the relationships.
        public ApplicationUser? User { get; set; }
        public DonationCause? DonationCause { get; set; }
    }
}
