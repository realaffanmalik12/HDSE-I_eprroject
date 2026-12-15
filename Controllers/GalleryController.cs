using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NGO.Data;
using NGO.Models;

namespace NGO.Controllers;

public class GalleryController : Controller
{
    private readonly NGOContext _context;
    private readonly NGO.Services.ImageStorage _imageStorage;

    public GalleryController(NGOContext context, NGO.Services.ImageStorage imageStorage)
    {
        _context = context;
        _imageStorage = imageStorage;
    }

    public async Task<IActionResult> Index()
    {
        var items = await _context.GalleryItems.AsNoTracking().Include(item => item.Program)
            .OrderByDescending(item => item.UploadedAt).ToListAsync();
        return View(items);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        await LoadPrograms();
        return View(new GalleryItem());
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6_000_000)]
    public async Task<IActionResult> Create([Bind("Title,Caption,ProgramId")] GalleryItem item, IFormFile? imageFile, CancellationToken cancellationToken)
    {
        item.ImageUrl = "pending";
        ModelState.Remove(nameof(GalleryItem.ImageUrl));
        if (imageFile is null || imageFile.Length == 0)
            ModelState.AddModelError("imageFile", "Please choose an image.");
        if (item.ProgramId.HasValue && !await _context.Programs.AnyAsync(program => program.Id == item.ProgramId))
            ModelState.AddModelError(nameof(item.ProgramId), "Select an existing program or leave it blank.");
        if (!ModelState.IsValid)
        {
            await LoadPrograms(item.ProgramId);
            return View(item);
        }

        item.ImageUrl = (await _imageStorage.SaveAsync(imageFile, ModelState, "imageFile", cancellationToken)) ?? string.Empty;
        if (!ModelState.IsValid)
        {
            await LoadPrograms(item.ProgramId);
            return View(item);
        }
        item.UploadedAt = DateTime.UtcNow;
        _context.GalleryItems.Add(item);
        await _context.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _context.GalleryItems.FindAsync(id);
        if (item is null) return NotFound();
        await LoadPrograms(item.ProgramId);
        return View(item);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6_000_000)]
    public async Task<IActionResult> Edit(int id, [Bind("Title,Caption,ProgramId")] GalleryItem input, IFormFile? imageFile, CancellationToken cancellationToken)
    {
        var item = await _context.GalleryItems.FindAsync(id);
        if (item is null) return NotFound();
        ModelState.Remove(nameof(GalleryItem.ImageUrl));
        if (input.ProgramId.HasValue && !await _context.Programs.AnyAsync(program => program.Id == input.ProgramId))
            ModelState.AddModelError(nameof(input.ProgramId), "Select an existing program or leave it blank.");
        if (!ModelState.IsValid)
        {
            input.ImageUrl = item.ImageUrl;
            await LoadPrograms(input.ProgramId);
            return View(input);
        }

        var previousImage = item.ImageUrl;
        var uploadedImage = await _imageStorage.SaveAsync(imageFile, ModelState, "imageFile", cancellationToken);
        if (!ModelState.IsValid)
        {
            input.ImageUrl = item.ImageUrl;
            await LoadPrograms(input.ProgramId);
            return View(input);
        }

        item.Title = input.Title;
        item.Caption = input.Caption;
        item.ProgramId = input.ProgramId;
        if (uploadedImage is not null) item.ImageUrl = uploadedImage;
        await _context.SaveChangesAsync(cancellationToken);
        if (uploadedImage is not null) await _imageStorage.DeleteAsync(previousImage);
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.GalleryItems.FindAsync(id);
        if (item is null) return NotFound();
        _context.GalleryItems.Remove(item);
        await _context.SaveChangesAsync();
        await _imageStorage.DeleteAsync(item.ImageUrl);
        return RedirectToAction(nameof(Index));
    }


    private async Task LoadPrograms(int? selectedId = null)
    {
        ViewBag.ProgramId = new SelectList(await _context.Programs.AsNoTracking()
            .OrderByDescending(program => program.ScheduleDate).ToListAsync(), "Id", "Title", selectedId);
    }
}
