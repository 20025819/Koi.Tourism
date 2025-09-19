using System.Linq;
using System.Threading.Tasks;
using Koi.Tourism.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Koi.Tourism.Controllers
{
    [Authorize(Roles = "Agency,Admin")]
    public class FeedbackController : Controller
    {
        private readonly AppDbContext _ctx;
        public FeedbackController(AppDbContext ctx) => _ctx = ctx;

        public async Task<IActionResult> Manage(int packageId)
        {
            var items = await _ctx.Feedback
                .Include(f => f.Booking)
                    .ThenInclude(b => b.TourSlot)
                .Where(f => f.Booking.TourSlot.TourPackageId == packageId)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();

            ViewBag.PackageId = packageId;
            return View(items);
        }

        [HttpPost]
        public async Task<IActionResult> Toggle(int id, int packageId)
        {
            var f = await _ctx.Feedback.FindAsync(id);
            if (f == null) return NotFound();

            f.Visible = !f.Visible;
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Manage), new { packageId });
        }
    }
}
