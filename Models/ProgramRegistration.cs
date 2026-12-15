using NGO.Data;
using System.ComponentModel.DataAnnotations;

namespace NGO.Models
{
    public class ProgramRegistration
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public int ProgramId { get; set; }

        [StringLength(400)]
        [Display(Name = "Interest / Volunteer Note")]
        public string? Notes { get; set; }

        [StringLength(30)]
        public string Status { get; set; } = "Interested"; // Interested, Confirmed, Cancelled

        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ApplicationUser User { get; set; } = null!;
        public Program Program { get; set; } = null!;
    }

    public class GalleryItem
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(140)]
        public string Title { get; set; } = string.Empty;

        [StringLength(300)]
        [Display(Name = "Image")]
        public string ImageUrl { get; set; } = string.Empty;

        [StringLength(400)]
        public string? Caption { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        // Optional link to a specific program
        [Display(Name = "Related Program")]
        public int? ProgramId { get; set; }

        // Navigation property
        public Program? Program { get; set; }
    }
}
