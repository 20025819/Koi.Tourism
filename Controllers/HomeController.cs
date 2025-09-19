using System;
using System.Linq;
using System.Threading.Tasks;
using Koi.Tourism.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Koi.Tourism.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _ctx;
        public HomeController(AppDbContext ctx) => _ctx = ctx;

        public async Task<IActionResult> Index(string? q)
        {
            var query = _ctx.TourPackages
                .Include(p => p.Images)
                .Include(p => p.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.ToLower().Trim();
                query = query.Where(p =>
                    p.Title.ToLower().Contains(q) ||
                    p.Description.ToLower().Contains(q) ||
                    p.Category.Name.ToLower().Contains(q));
            }

            var featured = await query
                .OrderBy(p => p.TourPackageId)
                .Take(12)
                .ToListAsync();

            var upcoming = await _ctx.TourSlots
                .Include(s => s.TourPackage).ThenInclude(p => p.Images)
                .Where(s => s.StartDate >= DateTime.UtcNow)
                .OrderBy(s => s.StartDate)
                .Take(4)
                .ToListAsync();

            var popular = await _ctx.TourPackages
                .Include(p => p.Images)
                .OrderByDescending(p => p.Slots.SelectMany(s => s.Bookings).Count())
                .Take(4)
                .ToListAsync();

            ViewBag.Upcoming = upcoming;
            ViewBag.Popular = popular;

            return View(featured); // IEnumerable<TourPackage>
        }
    }
}
