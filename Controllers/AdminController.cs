using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NGO.Data;
using NGO.Models;
using NGO.Services;

namespace NGO.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly NGOContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly InvitationDirectory _invitations;

    public AdminController(
        NGOContext context,
        UserManager<ApplicationUser> userManager,
        InvitationDirectory invitations)
    {
        _context = context;
        _userManager = userManager;
        _invitations = invitations;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.MemberCount = await _userManager.Users.CountAsync();
        ViewBag.NgoCount = await _context.Ngos.CountAsync();
        ViewBag.ProgramCount = await _context.Programs.CountAsync();
        ViewBag.OpenQueryCount = await _context.ContactQueries.CountAsync(query => !query.IsResolved);
        ViewBag.DonationCount = await _context.Donations.CountAsync();
        ViewBag.InvitationCount = await _context.FriendInvitations.CountAsync();
        ViewBag.Donations = await _context.Donations.AsNoTracking()
            .Include(donation => donation.DonationCause)
            .OrderByDescending(donation => donation.DonatedAt).Take(10).ToListAsync();
        ViewBag.RecentMembers = await _userManager.Users.AsNoTracking()
            .OrderByDescending(user => user.CreatedAt).Take(5).ToListAsync();
        ViewBag.OpenQueries = await _context.ContactQueries.AsNoTracking()
            .Where(query => !query.IsResolved)
            .OrderByDescending(query => query.CreatedAt).Take(5).ToListAsync();
        ViewBag.JoinedInvitationCount = await _context.FriendInvitations.CountAsync(invitation =>
            _userManager.Users.Any(user => user.Email != null && user.Email.ToLower() == invitation.RecipientEmail.ToLower()));
        return View();
    }

    public async Task<IActionResult> Members()
    {
        var members = await _userManager.Users.AsNoTracking()
            .OrderBy(user => user.FullName).ToListAsync();
        return View(members);
    }

    public async Task<IActionResult> Donations()
    {
        var donations = await _context.Donations.AsNoTracking()
            .Include(donation => donation.User)
            .Include(donation => donation.DonationCause)
            .OrderByDescending(donation => donation.DonatedAt).ToListAsync();
        return View(donations);
    }

    public async Task<IActionResult> Invitations()
    {
        var model = await _invitations.AdminAsync();
        return View(model);
    }

    public async Task<IActionResult> Pages()
    {
        var pages = await _context.SitePages.AsNoTracking()
            .OrderBy(page => page.SortOrder).ThenBy(page => page.Title).ToListAsync();
        return View(pages);
    }

    public async Task<IActionResult> EditPage(int id)
    {
        var page = await _context.SitePages.FindAsync(id);
        return page is null ? NotFound() : View(page);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
            public async Task<IActionResult> EditPage(int id, string? title, string? summary, string? body, int sortOrder, bool showInAboutMenu)
    {
        var page = await _context.SitePages.FindAsync(id);
        if (page is null) return NotFound();

        page.Title = (title ?? string.Empty).Trim();
        page.Summary = string.IsNullOrWhiteSpace(summary) ? null : summary.Trim();
        page.Body = (body ?? string.Empty).Trim();
        page.SortOrder = sortOrder;
        page.ShowInAboutMenu = showInAboutMenu;

        TryValidateModel(page);
        if (!ModelState.IsValid) return View(page);

        page.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        TempData["StatusMessage"] = $"Saved \"{page.Title}\".";
        return RedirectToAction(nameof(Pages));
    }
}
