using System.ComponentModel.DataAnnotations;

namespace NGO.Models
{
    public class CardPayment
    {
        [Required(ErrorMessage = "Enter the name printed on the card.")]
        [StringLength(120, MinimumLength = 2)]
        [Display(Name = "Name on card")]
        public string NameOnCard { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter the card number.")]
        [CreditCard(ErrorMessage = "Enter a valid card number.")]
        [StringLength(19, MinimumLength = 13)]
        [Display(Name = "Card number")]
        public string Number { get; set; } = string.Empty;

        [Required(ErrorMessage = "Select the expiry month.")]
        [Range(1, 12, ErrorMessage = "Select the expiry month.")]
        [Display(Name = "Expiry month")]
        public int ExpiryMonth { get; set; }

        [Required(ErrorMessage = "Select the expiry year.")]
        [Range(2000, 2100, ErrorMessage = "Select the expiry year.")]
        [Display(Name = "Expiry year")]
        public int ExpiryYear { get; set; }

        [Required(ErrorMessage = "Enter the security code.")]
        [RegularExpression(@"^\d{3,4}$", ErrorMessage = "The security code must be 3 or 4 digits.")]
        [Display(Name = "Security code")]
        public string Cvv { get; set; } = string.Empty;
    }
}
