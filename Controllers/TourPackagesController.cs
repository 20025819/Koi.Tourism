using System.Security.Claims;
using Koi.Tourism.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Koi.Tourism.Controllers
{
    public class TourPackagesController : Controller
    {
        private readonly AppDbContext _ctx;
        public TourPackagesController(AppDbContext ctx) => _ctx = ctx;

        [AllowAnonymous]
        public async Task<IActionResult> Index(string? q)
        {
            var query = _ctx.TourPackages
                .Include(p => p.Category)
                .Include(p => p.Images)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.ToLower().Trim();
                query = query.Where(p =>
                    p.Title.ToLower().Contains(q) ||
                    p.Description.ToLower().Contains(q) ||
                    p.Category!.Name.ToLower().Contains(q));
            }

            return View(await query.ToListAsync());
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var pkg = await _ctx.TourPackages
                .Include(p => p.Images)
                .Include(p => p.Slots)
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.TourPackageId == id);
            if (pkg == null) return NotFound();
            return View(pkg);
        }

        // ========= AGENCY / ADMIN MANAGE =========
        [Authorize(Roles = "Agency,Admin")]
        public async Task<IActionResult> Manage(int id)
        {
            var pkg = await _ctx.TourPackages
                .Include(p => p.Images)
                .Include(p => p.Slots)!.ThenInclude(s => s.Bookings)!.ThenInclude(b => b.User)
                .Include(p => p.Slots)!.ThenInclude(s => s.Bookings)!.ThenInclude(b => b.Payment)
                .Include(p => p.Agency)
                .FirstOrDefaultAsync(p => p.TourPackageId == id);
            if (pkg == null) return NotFound();

            if (!User.IsInRole("Admin"))
            {
                var uid = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                if (pkg.Agency.OwnerUserId != uid) return Forbid();
            }
            return View(pkg);
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Agency,Admin")]
        public async Task<IActionResult> AddSlot(int id, DateTime startDate, DateTime endDate, int capacity, decimal price)
        {
            var pkg = await _ctx.TourPackages.Include(p => p.Agency).FirstOrDefaultAsync(p => p.TourPackageId == id);
            if (pkg == null) return NotFound();

            if (!User.IsInRole("Admin"))
            {
                var uid = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                if (pkg.Agency.OwnerUserId != uid) return Forbid();
            }

            _ctx.TourSlots.Add(new TourSlot
            {
                TourPackageId = id,
                StartDate = startDate.Date,
                EndDate = endDate.Date,
                Capacity = capacity,
                Price = price
            });
            await _ctx.SaveChangesAsync();
            TempData["Ok"] = "Slot added.";
            return RedirectToAction(nameof(Manage), new { id });
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Agency,Admin")]
        public async Task<IActionResult> AddImage(int id, string url)
        {
            var pkg = await _ctx.TourPackages.Include(p => p.Agency).FirstOrDefaultAsync(p => p.TourPackageId == id);
            if (pkg == null) return NotFound();

            if (!User.IsInRole("Admin"))
            {
                var uid = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                if (pkg.Agency.OwnerUserId != uid) return Forbid();
            }

            if (!string.IsNullOrWhiteSpace(url))
            {
                _ctx.PackageImages.Add(new PackageImage { TourPackageId = id, Url = url.Trim() });
                await _ctx.SaveChangesAsync();
                TempData["Ok"] = "Image added.";
            }
            return RedirectToAction(nameof(Manage), new { id });
        }
    }
}
