using System.ComponentModel.DataAnnotations;

namespace NGO.Models
{
    public class Ngo
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "NGO name is required.")]
        [StringLength(150, MinimumLength = 2)]
        [Display(Name = "NGO Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Focus area is required.")]
        [StringLength(120)]
        [Display(Name = "Focus Area")]
        public string FocusArea { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(1500)]
        public string Description { get; set; } = string.Empty;

        [StringLength(300)]
        [Display(Name = "Photo")]
        public string? ImagePath { get; set; }

        [StringLength(250)]
        public string? Address { get; set; }

        [Phone(ErrorMessage = "Enter a valid phone number.")]
        [StringLength(30)]
        [Display(Name = "Contact Phone")]
        public string? ContactPhone { get; set; }

        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(150)]
        [Display(Name = "Contact Email")]
        public string? ContactEmail { get; set; }

        [Url(ErrorMessage = "Enter a valid website URL.")]
        [StringLength(250)]
        public string? WebsiteUrl { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<Program> Programs { get; set; } = new List<Program>();
    }
}
