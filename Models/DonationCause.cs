using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NGO.Models
{
    public class DonationCause
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Cause name is required.")]
        [StringLength(100, MinimumLength = 2)]
        [Display(Name = "Cause Name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(300)]
        [Display(Name = "Photo")]
        public string? ImagePath { get; set; }

        [Range(1, 10000000, ErrorMessage = "Suggested amount must be positive.")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Suggested Amount")]
        public decimal? SuggestedAmount { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation properties
        public ICollection<Donation> Donations { get; set; } = new List<Donation>();
    }
}
