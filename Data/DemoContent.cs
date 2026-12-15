using Microsoft.EntityFrameworkCore;
using NGO.Models;

namespace NGO.Data;

public static class DemoContent
{
    private static readonly Dictionary<string, string> CauseImages = new()
    {
        ["Children"] = "/assets/cause-children.svg",
        ["Education"] = "/assets/cause-education.svg",
        ["Disabled"] = "/assets/cause-disabled.svg",
        ["Woman"] = "/assets/cause-woman.svg",
        ["Youth"] = "/assets/cause-youth.svg",
        ["Elderly"] = "/assets/cause-elderly.svg"
    };

    private static readonly Dictionary<string, string> NgoImages = new()
    {
        ["Community Learning Network"] = "/assets/ngo-learning.svg",
        ["Healthy Neighbourhoods Foundation"] = "/assets/ngo-health.svg"
    };

    private static readonly Dictionary<string, string> PartnerLogos = new()
    {
        ["Community Support Co."] = "/assets/partner-support.svg",
        ["Good Neighbour Fund"] = "/assets/partner-fund.svg"
    };

    public static async Task EnsureAsync(NGOContext db)
    {
        foreach (var cause in await db.DonationCauses.ToListAsync())
        {
            if (string.IsNullOrWhiteSpace(cause.ImagePath) && CauseImages.TryGetValue(cause.Name, out var image))
            {
                cause.ImagePath = image;
            }
        }

        foreach (var ngo in await db.Ngos.ToListAsync())
        {
            if (string.IsNullOrWhiteSpace(ngo.ImagePath) && NgoImages.TryGetValue(ngo.Name, out var image))
            {
                ngo.ImagePath = image;
            }
        }

        foreach (var partner in await db.Partners.ToListAsync())
        {
            if (string.IsNullOrWhiteSpace(partner.LogoUrl) && PartnerLogos.TryGetValue(partner.CompanyName, out var logo))
            {
                partner.LogoUrl = logo;
            }
        }

        if (!await db.GalleryItems.AnyAsync())
        {
            var programs = await db.Programs
                .OrderBy(program => program.ScheduleDate)
                .Take(3)
                .ToListAsync();

            var gallery = new (string Title, string Caption, string Image)[]
            {
                ("Back to school day", "Learning supplies and mentoring for local children.", "/assets/gallery-school.svg"),
                ("Healthy families day", "A community day of wellbeing checks and family activities.", "/assets/gallery-health.svg"),
                ("Learning together", "Supported play and learning for specially challenged children.", "/assets/gallery-inclusion.svg")
            };

            for (var index = 0; index < programs.Count && index < gallery.Length; index++)
            {
                db.GalleryItems.Add(new GalleryItem
                {
                    Title = gallery[index].Title,
                    Caption = gallery[index].Caption,
                    ImageUrl = gallery[index].Image,
                    ProgramId = programs[index].Id,
                    UploadedAt = DateTime.UtcNow
                });
            }
        }

        await db.SaveChangesAsync();
    }
}
