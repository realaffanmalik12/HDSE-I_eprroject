using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NGO.Data;
using NGO.Models;

namespace NGO.Controllers;

[Authorize(Policy = "RegularUser")]
public class DonationController : Controller
{
    private readonly NGOContext _context;
    private readonly ILogger<DonationController> _logger;

    public DonationController(NGOContext context, ILogger<DonationController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? causeId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var profile = await _context.Users.AsNoTracking()
            .SingleOrDefaultAsync(user => user.Id == userId);
        if (profile is null) return NotFound();

        await LoadPageData();
        return View(new DonationViewModel
        {
            DonationCauseId = causeId ?? 0,
            DonorName = profile.FullName,
            DonorEmail = profile.Email ?? string.Empty,
            Card = new CardPayment
            {
                ExpiryMonth = DateTime.UtcNow.Month,
                ExpiryYear = DateTime.UtcNow.Year
            }
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DonationViewModel model)
    {
        await LoadPageData();

        var amountText = Request.Form[nameof(model.Amount)].ToString();
        if (ModelState.TryGetValue(nameof(model.Amount), out var amountState)
            && amountState.Errors.Count > 0
            && !string.IsNullOrWhiteSpace(amountText)
            && !decimal.TryParse(amountText, out _))
        {
            amountState.Errors.Clear();
            ModelState.AddModelError(nameof(model.Amount), "Enter a valid donation amount.");
        }

        if (!await _context.DonationCauses.AnyAsync(cause => cause.Id == model.DonationCauseId && cause.IsActive))
        {
            ModelState.AddModelError(nameof(model.DonationCauseId), "Please choose an active donation cause.");
        }

        var today = DateTime.UtcNow;
        if (model.Card.ExpiryYear < today.Year
            || (model.Card.ExpiryYear == today.Year && model.Card.ExpiryMonth < today.Month))
        {
            ModelState.AddModelError("Card.ExpiryYear", "The card expiry date must be in the future.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var cardDigits = new string(model.Card.Number.Where(char.IsDigit).ToArray());
        var cardLast4 = cardDigits[^4..];
        var cardBrand = DetectCardBrand(cardDigits);

        var donation = new Donation
        {
            Amount = model.Amount!.Value,
            DonationCauseId = model.DonationCauseId,
            DonorName = model.DonorName.Trim(),
            DonorEmail = model.DonorEmail.Trim(),
            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
            TransactionReference = Guid.NewGuid().ToString("N"),
            Status = "Submitted",
            CardBrand = cardBrand,
            CardLast4 = cardLast4,
            Notes = $"Demo card payment validated ({cardBrand} ending {cardLast4}). No real charge was made.",
            DonatedAt = DateTime.UtcNow
        };

        _context.Donations.Add(donation);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Unable to save a donation pledge for user {UserId}.", donation.UserId);
            ModelState.AddModelError(string.Empty, "We could not submit your pledge right now. Please try again.");
            return View(model);
        }

        TempData["DonationSubmitted"] = true;
        return RedirectToAction(nameof(Receipt), new { id = donation.Id });
    }

    public async Task<IActionResult> Receipt(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var donation = await _context.Donations.AsNoTracking()
            .Include(item => item.DonationCause)
            .SingleOrDefaultAsync(item => item.Id == id && item.UserId == userId);
        return donation is null ? NotFound() : View(donation);
    }

    public async Task<IActionResult> MyDonations()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var donations = await _context.Donations.AsNoTracking()
            .Include(item => item.DonationCause)
            .Where(item => item.UserId == userId)
            .OrderByDescending(item => item.DonatedAt).ToListAsync();
        return View(donations);
    }

    private async Task LoadPageData()
    {
        ViewBag.Causes = await _context.DonationCauses.AsNoTracking()
            .Where(cause => cause.IsActive).OrderBy(cause => cause.Name).ToListAsync();
        var page = await _context.SitePages.AsNoTracking()
            .SingleOrDefaultAsync(item => item.Slug == "donate");
        ViewBag.Intro = page?.Summary ?? "Your donation supports a specific cause.";
    }

    private static string DetectCardBrand(string digits)
    {
        if (digits.StartsWith('4')) return "Visa";
        if (digits.StartsWith('5') || digits.StartsWith('2')) return "Mastercard";
        if (digits.StartsWith("34") || digits.StartsWith("37")) return "American Express";
        if (digits.StartsWith('6')) return "Discover";
        return "Card";
    }
}
