using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NGO.Data;
using NGO.Models;

namespace NGO.Controllers
{
    public class HomeController : Controller
    {
        private readonly NGOContext _context;

        public HomeController(NGOContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Causes = await _context.DonationCauses.AsNoTracking()
                .Where(cause => cause.IsActive).OrderBy(cause => cause.Name).ToListAsync();
            ViewBag.Programs = await _context.Programs.AsNoTracking()
                .Include(program => program.Ngo)
                .Where(program => program.Status != "Completed" && program.Ngo.IsActive)
                .OrderBy(program => program.ScheduleDate).Take(3).ToListAsync();
            ViewBag.Partners = await _context.Partners.AsNoTracking()
                .Where(partner => partner.IsFeatured && partner.IsActive)
                .OrderBy(partner => partner.CompanyName).Take(6).ToListAsync();
            ViewBag.Ngos = await _context.Ngos.AsNoTracking()
                .Where(ngo => ngo.IsActive).OrderBy(ngo => ngo.Name).Take(6).ToListAsync();
            ViewBag.Gallery = await _context.GalleryItems.AsNoTracking()
                .OrderByDescending(item => item.UploadedAt).Take(3).ToListAsync();
            ViewBag.CauseCount = await _context.DonationCauses.CountAsync(cause => cause.IsActive);
            ViewBag.ProgramCount = await _context.Programs.CountAsync(program => program.Status != "Completed" && program.Ngo.IsActive);
            ViewBag.NgoCount = await _context.Ngos.CountAsync(ngo => ngo.IsActive);
            return View();
        }

        public async Task<IActionResult> About()
        {
            var sections = await _context.SitePages.AsNoTracking()
                .Where(page => page.ShowInAboutMenu)
                .OrderBy(page => page.SortOrder).ToListAsync();
            return View(sections);
        }

        [HttpGet("about/{slug}")]
        public async Task<IActionResult> AboutSection(string slug)
        {
            var page = await LoadPage(slug);
            if (page is null) return NotFound();
            ViewBag.ShowContactCta = false;
            ViewBag.IsAboutSection = true;
            return View("Page", page);
        }

        public async Task<IActionResult> HelpCentre()
        {
            var page = await LoadPage("help-centre");
            if (page is null) return NotFound();
            ViewBag.ShowContactCta = true;
            return View("Page", page);
        }

        public async Task<IActionResult> ContactUs()
        {
            var page = await LoadPage("contact-us");
            if (page is null) return NotFound();
            ViewBag.ShowContactCta = true;
            return View("Page", page);
        }

        public IActionResult Donate(int? causeId)
        {
            if (User.IsInRole("User") && !User.IsInRole("Admin"))
            {
                return RedirectToAction("Create", "Donation", new { causeId });
            }

            if (User.IsInRole("Admin"))
            {
                return RedirectToAction("Index", "DonationCause");
            }

            return RedirectToPage("/Account/Login", new
            {
                area = "Identity",
                returnUrl = Url.Action("Create", "Donation", new { causeId })
            });
        }

        public IActionResult Privacy() => View();

        public IActionResult Terms() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int? statusCode = null)
        {
            return View(new ErrorViewModel
            {
                RequestId = HttpContext.TraceIdentifier,
                StatusCode = statusCode
            });
        }

        private Task<SitePage?> LoadPage(string slug) => _context.SitePages.AsNoTracking()
            .FirstOrDefaultAsync(page => page.Slug == slug);
    }
}
