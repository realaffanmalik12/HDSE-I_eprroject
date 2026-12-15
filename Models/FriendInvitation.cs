using NGO.Data;
using System.ComponentModel.DataAnnotations;

namespace NGO.Models
{
    public class FriendInvitation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string SenderUserId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Friend's email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(150)]
        [Display(Name = "Recipient Email")]
        public string RecipientEmail { get; set; } = string.Empty;

        [StringLength(600)]
        [Display(Name = "Personal Message")]
        public string? PersonalMessage { get; set; }

        public bool IsSent { get; set; } = true;

        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public ApplicationUser SenderUser { get; set; } = null!;
    }
}
