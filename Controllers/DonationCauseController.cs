
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NGO.Data;
using NGO.Models;
public class DonationCauseController : Controller
{
    private readonly NGOContext _context;
    private readonly NGO.Services.ImageStorage _imageStorage;

    public DonationCauseController(NGOContext context, NGO.Services.ImageStorage imageStorage)
    {
        _context = context;
        _imageStorage = imageStorage;
    }

    // GET: DONATIONCAUSES
    public async Task<IActionResult> Index()
    {
        var causes = _context.DonationCauses.AsNoTracking();
        if (!User.IsInRole("Admin"))
        {
            causes = causes.Where(cause => cause.IsActive);
        }
        return View(await causes.OrderBy(cause => cause.Name).ToListAsync());
    }

    // GET: DONATIONCAUSES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var causes = _context.DonationCauses.AsNoTracking();
        if (!User.IsInRole("Admin"))
        {
            causes = causes.Where(item => item.IsActive);
        }
        var donationcause = await causes.FirstOrDefaultAsync(item => item.Id == id);
        if (donationcause == null)
        {
            return NotFound();
        }

        return View(donationcause);
    }

    // GET: DONATIONCAUSES/Create
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View();
    }

    // POST: DONATIONCAUSES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6_000_000)]
    public async Task<IActionResult> Create([Bind("Name,Description,SuggestedAmount,IsActive")] DonationCause donationcause, IFormFile? imageFile, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(donationcause);

        donationcause.ImagePath = await _imageStorage.SaveAsync(imageFile, ModelState, "imageFile", cancellationToken);
        if (!ModelState.IsValid) return View(donationcause);
        _context.DonationCauses.Add(donationcause);
        await _context.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    // GET: DONATIONCAUSES/Edit/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var donationcause = await _context.DonationCauses.FindAsync(id);
        if (donationcause == null)
        {
            return NotFound();
        }
        return View(donationcause);
    }

    // POST: DONATIONCAUSES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6_000_000)]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,SuggestedAmount,IsActive")] DonationCause input, IFormFile? imageFile, CancellationToken cancellationToken)
    {
        if (id != input.Id) return NotFound();
        var donationcause = await _context.DonationCauses.FindAsync(id);
        if (donationcause is null) return NotFound();
        if (!ModelState.IsValid)
        {
            input.ImagePath = donationcause.ImagePath;
            return View(input);
        }

        var previousImage = donationcause.ImagePath;
        var uploadedImage = await _imageStorage.SaveAsync(imageFile, ModelState, "imageFile", cancellationToken);
        if (!ModelState.IsValid)
        {
            input.ImagePath = donationcause.ImagePath;
            return View(input);
        }

        donationcause.Name = input.Name;
        donationcause.Description = input.Description;
        donationcause.SuggestedAmount = input.SuggestedAmount;
        donationcause.IsActive = input.IsActive;
        if (uploadedImage is not null) donationcause.ImagePath = uploadedImage;
        await _context.SaveChangesAsync(cancellationToken);
        if (uploadedImage is not null) await _imageStorage.DeleteAsync(previousImage);
        return RedirectToAction(nameof(Index));
    }

    // GET: DONATIONCAUSES/Delete/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var donationcause = await _context.DonationCauses
            .FirstOrDefaultAsync(m => m.Id == id);
        if (donationcause == null)
        {
            return NotFound();
        }

        return View(donationcause);
    }

    // POST: DONATIONCAUSES/Delete/5
    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var donationcause = await _context.DonationCauses.FindAsync(id);
        if (donationcause != null)
        {
            if (await _context.Donations.AnyAsync(donation => donation.DonationCauseId == id))
            {
                TempData["StatusMessage"] = "This cause cannot be deleted because donations reference it. Set it inactive instead.";
                return RedirectToAction(nameof(Index));
            }
            _context.DonationCauses.Remove(donationcause);
            await _context.SaveChangesAsync();
            await _imageStorage.DeleteAsync(donationcause.ImagePath);
            return RedirectToAction(nameof(Index));
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool DonationCauseExists(int? id)
    {
        return _context.DonationCauses.Any(e => e.Id == id);
    }
}
