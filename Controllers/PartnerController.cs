
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NGO.Data;
using NGO.Models;
public class PartnerController : Controller
{
    private readonly NGOContext _context;
    private readonly NGO.Services.ImageStorage _imageStorage;

    public PartnerController(NGOContext context, NGO.Services.ImageStorage imageStorage)
    {
        _context = context;
        _imageStorage = imageStorage;
    }

    // GET: PARTNERS
    public async Task<IActionResult> Index()
    {
        var partners = _context.Partners.AsNoTracking();
        if (!User.IsInRole("Admin"))
        {
            partners = partners.Where(partner => partner.IsActive);
        }
        return View(await partners.OrderBy(partner => partner.CompanyName).ToListAsync());
    }

    // GET: PARTNERS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var partners = _context.Partners.AsNoTracking();
        if (!User.IsInRole("Admin"))
        {
            partners = partners.Where(item => item.IsActive);
        }
        var partner = await partners.FirstOrDefaultAsync(item => item.Id == id);
        if (partner == null)
        {
            return NotFound();
        }

        return View(partner);
    }

    // GET: PARTNERS/Create
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View();
    }

    // POST: PARTNERS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6_000_000)]
    public async Task<IActionResult> Create([Bind("CompanyName,WebsiteUrl,ContributionSummary,IsFeatured")] Partner partner, IFormFile? imageFile, CancellationToken cancellationToken)
    {
        partner.LogoUrl = "pending";
        ModelState.Remove(nameof(Partner.LogoUrl));
        if (imageFile is null || imageFile.Length == 0)
            ModelState.AddModelError("imageFile", "Please choose a logo image.");
        if (!ModelState.IsValid) return View(partner);

        partner.LogoUrl = (await _imageStorage.SaveAsync(imageFile, ModelState, "imageFile", cancellationToken)) ?? string.Empty;
        if (!ModelState.IsValid) return View(partner);
        partner.CreatedAt = DateTime.UtcNow;
        partner.IsActive = true;
        _context.Partners.Add(partner);
        await _context.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    // GET: PARTNERS/Edit/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var partner = await _context.Partners.FindAsync(id);
        if (partner == null)
        {
            return NotFound();
        }
        return View(partner);
    }

    // POST: PARTNERS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6_000_000)]
    public async Task<IActionResult> Edit(int id, [Bind("Id,CompanyName,WebsiteUrl,ContributionSummary,IsFeatured")] Partner input, IFormFile? imageFile, CancellationToken cancellationToken)
    {
        if (id != input.Id) return NotFound();
        var partner = await _context.Partners.FindAsync(id);
        if (partner is null) return NotFound();
        ModelState.Remove(nameof(Partner.LogoUrl));
        if (!ModelState.IsValid)
        {
            input.LogoUrl = partner.LogoUrl;
            return View(input);
        }

        var previousImage = partner.LogoUrl;
        var uploadedImage = await _imageStorage.SaveAsync(imageFile, ModelState, "imageFile", cancellationToken);
        if (!ModelState.IsValid)
        {
            input.LogoUrl = partner.LogoUrl;
            return View(input);
        }

        partner.CompanyName = input.CompanyName;
        partner.WebsiteUrl = input.WebsiteUrl;
        partner.ContributionSummary = input.ContributionSummary;
        partner.IsFeatured = input.IsFeatured;
        if (uploadedImage is not null) partner.LogoUrl = uploadedImage;
        await _context.SaveChangesAsync(cancellationToken);
        if (uploadedImage is not null) await _imageStorage.DeleteAsync(previousImage);
        return RedirectToAction(nameof(Index));
    }

    // GET: PARTNERS/Delete/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var partner = await _context.Partners
            .FirstOrDefaultAsync(m => m.Id == id);
        if (partner == null)
        {
            return NotFound();
        }

        return View(partner);
    }

    // POST: PARTNERS/Delete/5
    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var partner = await _context.Partners.FindAsync(id);
        if (partner != null)
        {
            _context.Partners.Remove(partner);
            await _context.SaveChangesAsync();
            await _imageStorage.DeleteAsync(partner.LogoUrl);
            return RedirectToAction(nameof(Index));
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetActive(int id, bool isActive)
    {
        var partner = await _context.Partners.FindAsync(id);
        if (partner is null) return NotFound();
        partner.IsActive = isActive;
        await _context.SaveChangesAsync();
        TempData["StatusMessage"] = isActive ? "Partner restored." : "Partner suspended.";
        return RedirectToAction(nameof(Index));
    }

    private bool PartnerExists(int? id)
    {
        return _context.Partners.Any(e => e.Id == id);
    }
}
