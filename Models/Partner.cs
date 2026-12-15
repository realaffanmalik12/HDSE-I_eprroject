using System.ComponentModel.DataAnnotations;

namespace NGO.Models
{
    public class Partner
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Company/Partner name is required.")]
        [StringLength(150, MinimumLength = 2)]
        [Display(Name = "Partner Name")]
        public string CompanyName { get; set; } = string.Empty;

        [StringLength(300)]
        [Display(Name = "Logo")]
        public string LogoUrl { get; set; } = string.Empty;

        [Url(ErrorMessage = "Enter a valid website URL.")]
        [StringLength(250)]
        [Display(Name = "Website URL")]
        public string? WebsiteUrl { get; set; }

        [StringLength(600)]
        [Display(Name = "Contribution Summary")]
        public string? ContributionSummary { get; set; }

        public bool IsFeatured { get; set; } = true;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
