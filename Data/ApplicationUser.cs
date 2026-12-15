using Microsoft.AspNetCore.Identity;
using NGO.Models;
using System.ComponentModel.DataAnnotations;
namespace NGO.Data;
// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(120, MinimumLength = 2)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [StringLength(120)]
    [Display(Name = "Profession / Occupation")]
    public string? Profession { get; set; }

    [StringLength(150)]
    [Display(Name = "Organization / Company")]
    public string? Organization { get; set; }

    [StringLength(250)]
    public string? Address { get; set; }

    [StringLength(80)]
    public string? City { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<Donation> Donations { get; set; } = new List<Donation>();
    public ICollection<ProgramRegistration> ProgramRegistrations { get; set; } = new List<ProgramRegistration>();
    public ICollection<ContactQuery> ContactQueries { get; set; } = new List<ContactQuery>();
    public ICollection<FriendInvitation> SentInvitations { get; set; } = new List<FriendInvitation>();
}
