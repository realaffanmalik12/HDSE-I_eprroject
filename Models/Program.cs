using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;

namespace NGO.Models
{
    public class Program
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Program title is required.")]
        [StringLength(160, MinimumLength = 3)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required.")]
        [StringLength(80)]
        public string Category { get; set; } = string.Empty; // Education, Health Care, Privileged Children

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Schedule date is required.")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Schedule Date")]
        public DateTime ScheduleDate { get; set; }

        [Required(ErrorMessage = "Location is required.")]
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;

        [StringLength(40)]
        public string Status { get; set; } = "Upcoming"; // Upcoming, Ongoing, Completed

        // Foreign key
        [Required(ErrorMessage = "Please select an NGO.")]
        [Display(Name = "Organizing NGO")]
        public int NgoId { get; set; }

        // Navigation properties
        [ValidateNever]
        public Ngo Ngo { get; set; } = null!;
        public ICollection<ProgramRegistration> Registrations { get; set; } = new List<ProgramRegistration>();
        public ICollection<GalleryItem> GalleryItems { get; set; } = new List<GalleryItem>();
    }
}

