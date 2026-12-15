using System.ComponentModel.DataAnnotations;

namespace NGO.Models
{
    public class SitePage
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(80)]
        [Display(Name = "URL slug")]
        public string Slug { get; set; } = string.Empty;

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(150, MinimumLength = 2)]
        public string Title { get; set; } = string.Empty;

        [StringLength(300)]
        [Display(Name = "Short summary")]
        public string? Summary { get; set; }

        [Required(ErrorMessage = "Content is required.")]
        [StringLength(8000)]
        public string Body { get; set; } = string.Empty;

        [Display(Name = "Menu order")]
        [Range(0, 100)]
        public int SortOrder { get; set; }

        [Display(Name = "Show in About us menu")]
        public bool ShowInAboutMenu { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
