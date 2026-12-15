using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NGO.Data;
using NGO.Models;
using NGO.Services;

namespace NGO.Controllers;

[Authorize(Policy = "RegularUser")]
public class DashboardController : Controller
{
    private readonly NGOContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly InvitationDirectory _invitations;

    public DashboardController(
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
        var member = await _userManager.GetUserAsync(User);
        if (member is null) return Challenge();

        var donations = await _context.Donations.AsNoTracking()
            .Include(donation => donation.DonationCause)
            .Where(donation => donation.UserId == member.Id)
            .OrderByDescending(donation => donation.DonatedAt)
            .ToListAsync();

        var queries = await _context.ContactQueries.AsNoTracking()
            .Where(query => query.UserId == member.Id)
            .OrderByDescending(query => query.CreatedAt)
            .Take(5)
            .ToListAsync();

        var registrations = await _context.ProgramRegistrations.AsNoTracking()
            .Include(registration => registration.Program)
            .ThenInclude(program => program.Ngo)
            .Where(registration => registration.UserId == member.Id)
            .OrderByDescending(registration => registration.RegisteredAt)
            .Take(5)
            .ToListAsync();

        var model = new MemberDashboardViewModel
        {
            Member = member,
            Donations = donations,
            TotalDonated = donations.Sum(donation => donation.Amount),
            Invitations = await _invitations.ForSenderAsync(member.Id),
            Queries = queries,
            OpenQueryCount = await _context.ContactQueries
                .CountAsync(query => query.UserId == member.Id && !query.IsResolved),
            Registrations = registrations
        };

        return View(model);
    }
}
