
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NGO.Data;
using NGO.Models;
public class NgoController : Controller
{
    private readonly NGOContext _context;
    private readonly NGO.Services.ImageStorage _imageStorage;

    public NgoController(NGOContext context, NGO.Services.ImageStorage imageStorage)
    {
        _context = context;
        _imageStorage = imageStorage;
    }

    // GET: NGOS
    public async Task<IActionResult> Index()
    {
        var ngos = _context.Ngos.AsNoTracking();
        if (!User.IsInRole("Admin"))
        {
            ngos = ngos.Where(ngo => ngo.IsActive);
        }
        return View(await ngos.OrderBy(ngo => ngo.Name).ToListAsync());
    }

    // GET: NGOS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var ngos = _context.Ngos.AsNoTracking();
        if (!User.IsInRole("Admin"))
        {
            ngos = ngos.Where(item => item.IsActive);
        }
        var ngo = await ngos.FirstOrDefaultAsync(item => item.Id == id);
        if (ngo == null)
        {
            return NotFound();
        }

        return View(ngo);
    }

    // GET: NGOS/Create
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View();
    }

    // POST: NGOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6_000_000)]
    public async Task<IActionResult> Create([Bind("Name,FocusArea,Description,Address,ContactPhone,ContactEmail,WebsiteUrl,IsActive")] Ngo ngo, IFormFile? imageFile, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(ngo);

        ngo.ImagePath = await _imageStorage.SaveAsync(imageFile, ModelState, "imageFile", cancellationToken);
        if (!ModelState.IsValid) return View(ngo);
        ngo.AddedAt = DateTime.UtcNow;
        _context.Ngos.Add(ngo);
        await _context.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    // GET: NGOS/Edit/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var ngo = await _context.Ngos.FindAsync(id);
        if (ngo == null)
        {
            return NotFound();
        }
        return View(ngo);
    }

    // POST: NGOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6_000_000)]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,FocusArea,Description,Address,ContactPhone,ContactEmail,WebsiteUrl,IsActive")] Ngo input, IFormFile? imageFile, CancellationToken cancellationToken)
    {
        if (id != input.Id) return NotFound();
        var ngo = await _context.Ngos.FindAsync(id);
        if (ngo is null) return NotFound();
        if (!ModelState.IsValid)
        {
            input.ImagePath = ngo.ImagePath;
            return View(input);
        }

        var previousImage = ngo.ImagePath;
        var uploadedImage = await _imageStorage.SaveAsync(imageFile, ModelState, "imageFile", cancellationToken);
        if (!ModelState.IsValid)
        {
            input.ImagePath = ngo.ImagePath;
            return View(input);
        }

        ngo.Name = input.Name;
        ngo.FocusArea = input.FocusArea;
        ngo.Description = input.Description;
        ngo.Address = input.Address;
        ngo.ContactPhone = input.ContactPhone;
        ngo.ContactEmail = input.ContactEmail;
        ngo.WebsiteUrl = input.WebsiteUrl;
        ngo.IsActive = input.IsActive;
        if (uploadedImage is not null) ngo.ImagePath = uploadedImage;
        await _context.SaveChangesAsync(cancellationToken);
        if (uploadedImage is not null) await _imageStorage.DeleteAsync(previousImage);
        return RedirectToAction(nameof(Index));
    }

    // GET: NGOS/Delete/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var ngo = await _context.Ngos
            .FirstOrDefaultAsync(m => m.Id == id);
        if (ngo == null)
        {
            return NotFound();
        }

        return View(ngo);
    }

    // POST: NGOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var ngo = await _context.Ngos.FindAsync(id);
        if (ngo != null)
        {
            if (await _context.Programs.AnyAsync(program => program.NgoId == id))
            {
                TempData["StatusMessage"] = "This NGO cannot be deleted because it has programmes.";
                return RedirectToAction(nameof(Index));
            }
            _context.Ngos.Remove(ngo);
            await _context.SaveChangesAsync();
            await _imageStorage.DeleteAsync(ngo.ImagePath);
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
        var ngo = await _context.Ngos.FindAsync(id);
        if (ngo is null) return NotFound();
        ngo.IsActive = isActive;
        await _context.SaveChangesAsync();
        TempData["StatusMessage"] = isActive ? "NGO restored." : "NGO suspended.";
        return RedirectToAction(nameof(Index));
    }

    private bool NgoExists(int? id)
    {
        return _context.Ngos.Any(e => e.Id == id);
    }
}
