using System.ComponentModel.DataAnnotations;

namespace NGO.Models
{
    public class DonationViewModel
    {
        [Required(ErrorMessage = "Donation amount is required.")]
        [Range(1, 10000000, ErrorMessage = "Amount must be between 1 and 10,000,000.")]
        [Display(Name = "Amount")]
        public decimal? Amount { get; set; }

        [Required(ErrorMessage = "Please enter your name.")]
        [StringLength(120, MinimumLength = 2)]
        [Display(Name = "Your name")]
        public string DonorName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your email address.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(256)]
        [Display(Name = "Email address")]
        public string DonorEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a donation cause.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a donation cause.")]
        [Display(Name = "Cause")]
        public int DonationCauseId { get; set; }

        public CardPayment Card { get; set; } = new();
    }
}
