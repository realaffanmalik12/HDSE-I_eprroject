using NGO.Data;
using System.ComponentModel.DataAnnotations;

namespace NGO.Models
{
    public class ContactQuery
    {
        [Key]
        public int Id { get; set; }

        // Filled from the signed-in account, never typed on the form.
        [StringLength(120)]
        [Display(Name = "Sender Name")]
        public string SenderName { get; set; } = string.Empty;

        // Account email, kept for the administrator's reference. No email is sent.
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Subject is required.")]
        [StringLength(180)]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Message is required.")]
        [StringLength(2500)]
        public string Message { get; set; } = string.Empty;

        [StringLength(2500)]
        [Display(Name = "Admin Reply")]
        public string? AdminReply { get; set; }

        public bool IsResolved { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? RepliedAt { get; set; }

        // The member who raised the query.
        public string? UserId { get; set; }

        public ApplicationUser? User { get; set; }
    }
}
