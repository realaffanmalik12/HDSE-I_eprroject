using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NGO.Data;
using NGO.Models;

namespace NGO.Controllers;

public class ProgramController : Controller
{
    private readonly NGOContext _context;

    public ProgramController(NGOContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        IQueryable<NGO.Models.Program> programsQuery = _context.Programs.AsNoTracking()
            .Include(program => program.Ngo);
        if (!User.IsInRole("Admin"))
        {
            programsQuery = programsQuery.Where(program => program.Ngo.IsActive);
        }
        var programs = await programsQuery.OrderBy(program => program.ScheduleDate).ToListAsync();
        return View(programs);
    }

    public async Task<IActionResult> Details(int id)
    {
        IQueryable<NGO.Models.Program> programsQuery = _context.Programs.AsNoTracking()
            .Include(item => item.Ngo);
        if (!User.IsInRole("Admin"))
        {
            programsQuery = programsQuery.Where(item => item.Ngo.IsActive);
        }
        var program = await programsQuery.SingleOrDefaultAsync(item => item.Id == id);
        return program is null ? NotFound() : View(program);
    }

    [Authorize(Policy = "RegularUser")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(int id, string? notes)
    {
        var program = await _context.Programs
            .SingleOrDefaultAsync(item => item.Id == id && item.Ngo.IsActive);
        if (program is null || program.Status == "Completed") return NotFound();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        if (await _context.ProgramRegistrations.AnyAsync(registration =>
            registration.ProgramId == id && registration.UserId == userId))
        {
            TempData["StatusMessage"] = "You are already registered for this program.";
            return RedirectToAction(nameof(Details), new { id });
        }

        if (notes?.Length > 400)
        {
            TempData["StatusMessage"] = "Your interest note is too long.";
            return RedirectToAction(nameof(Details), new { id });
        }

        _context.ProgramRegistrations.Add(new ProgramRegistration
        {
            ProgramId = id,
            UserId = userId,
            Notes = notes?.Trim(),
            Status = "Interested",
            RegisteredAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();
        TempData["StatusMessage"] = "Your interest has been recorded.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        await LoadNgos();
        return View(new NGO.Models.Program { ScheduleDate = DateTime.UtcNow.AddDays(1), Status = "Upcoming" });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(NGO.Models.Program program)
    {
        await ValidateProgram(program);
        if (!ModelState.IsValid)
        {
            await LoadNgos(program.NgoId);
            return View(program);
        }

        _context.Programs.Add(program);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var program = await _context.Programs.FindAsync(id);
        if (program is null) return NotFound();
        await LoadNgos(program.NgoId);
        return View(program);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, NGO.Models.Program input)
    {
        var program = await _context.Programs.FindAsync(id);
        if (program is null) return NotFound();

        await ValidateProgram(input);
        if (!ModelState.IsValid)
        {
            await LoadNgos(input.NgoId);
            return View(input);
        }

        program.Title = input.Title;
        program.Category = input.Category;
        program.Description = input.Description;
        program.ScheduleDate = input.ScheduleDate;
        program.Location = input.Location;
        program.Status = input.Status;
        program.NgoId = input.NgoId;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var program = await _context.Programs.AsNoTracking().Include(item => item.Ngo)
            .SingleOrDefaultAsync(item => item.Id == id);
        return program is null ? NotFound() : View(program);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var program = await _context.Programs.FindAsync(id);
        if (program is null) return NotFound();
        if (await _context.ProgramRegistrations.AnyAsync(item => item.ProgramId == id)
            || await _context.GalleryItems.AnyAsync(item => item.ProgramId == id))
        {
            TempData["StatusMessage"] = "Delete blocked: this program has registrations or gallery items. Mark it completed instead.";
            return RedirectToAction(nameof(Index));
        }

        _context.Programs.Remove(program);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadNgos(int? selectedId = null)
    {
        ViewBag.NgoId = new SelectList(await _context.Ngos.AsNoTracking()
            .Where(ngo => ngo.IsActive).OrderBy(ngo => ngo.Name).ToListAsync(), "Id", "Name", selectedId);
    }

    private async Task ValidateProgram(NGO.Models.Program program)
    {
        var dateText = Request.Form[nameof(program.ScheduleDate)].ToString();
        if (ModelState.TryGetValue(nameof(program.ScheduleDate), out var dateState)
            && dateState.Errors.Count > 0 && !DateTime.TryParse(dateText, out _))
        {
            dateState.Errors.Clear();
            ModelState.AddModelError(nameof(program.ScheduleDate), string.IsNullOrWhiteSpace(dateText)
                ? "Schedule date is required."
                : "Enter a valid schedule date and time.");
        }

        if (!await _context.Ngos.AnyAsync(ngo => ngo.Id == program.NgoId && ngo.IsActive))
            ModelState.AddModelError(nameof(program.NgoId), "Select an active NGO.");
        if (!NGO.Models.ProgramCategories.All.Contains(program.Category))
            ModelState.AddModelError(nameof(program.Category), "Select a programme category.");
        if (program.Status is not ("Upcoming" or "Ongoing" or "Completed"))
            ModelState.AddModelError(nameof(program.Status), "Select a valid status.");
    }
}
