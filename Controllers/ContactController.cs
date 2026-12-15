using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NGO.Data;
using NGO.Models;

namespace NGO.Controllers;

public class ContactController : Controller
{
    private readonly NGOContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public ContactController(NGOContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [Authorize(Policy = "RegularUser")]
    public async Task<IActionResult> Create()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return Challenge();

        return View(new ContactQuery
        {
            SenderName = user.FullName,
            Email = user.Email ?? string.Empty
        });
    }

    [HttpPost]
    [Authorize(Policy = "RegularUser")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Subject,Message")] ContactQuery query)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return Challenge();

        query.SenderName = user.FullName;
        query.Email = user.Email ?? string.Empty;
        query.UserId = user.Id;
        query.Subject = (query.Subject ?? string.Empty).Trim();
        query.Message = (query.Message ?? string.Empty).Trim();
        query.AdminReply = null;
        query.IsResolved = false;
        query.CreatedAt = DateTime.UtcNow;

        if (!ModelState.IsValid) return View(query);

        _context.ContactQueries.Add(query);
        await _context.SaveChangesAsync();
        TempData["StatusMessage"] = "Query sent. The administrator's reply will appear under My queries.";
        return RedirectToAction(nameof(MyQueries));
    }

    [Authorize(Policy = "RegularUser")]
    public async Task<IActionResult> MyQueries()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var queries = await _context.ContactQueries.AsNoTracking()
            .Where(query => query.UserId == userId)
            .OrderByDescending(query => query.CreatedAt).ToListAsync();
        return View(queries);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AdminIndex()
    {
        var queries = await _context.ContactQueries.AsNoTracking()
            .OrderBy(query => query.IsResolved).ThenByDescending(query => query.CreatedAt).ToListAsync();
        return View(queries);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Reply(int id)
    {
        var query = await _context.ContactQueries.FindAsync(id);
        return query is null ? NotFound() : View(query);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reply(int id, string? adminReply, bool isResolved)
    {
        var query = await _context.ContactQueries.FindAsync(id);
        if (query is null) return NotFound();
        if (adminReply?.Length > 2500)
        {
            ModelState.AddModelError(string.Empty, "The reply is too long. Shorten it to 2500 characters or fewer.");
            query.AdminReply = adminReply;
            return View(query);
        }

        query.AdminReply = string.IsNullOrWhiteSpace(adminReply) ? null : adminReply.Trim();
        query.IsResolved = isResolved;
        query.RepliedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        TempData["StatusMessage"] = "Reply saved. The member can read it under My queries.";
        return RedirectToAction(nameof(AdminIndex));
    }
}
