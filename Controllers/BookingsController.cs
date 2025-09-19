using System.Security.Claims;
using Koi.Tourism.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Koi.Tourism.Controllers
{
    [Authorize]
    public class BookingsController : Controller
    {
        private readonly AppDbContext _ctx;
        public BookingsController(AppDbContext ctx) => _ctx = ctx;

        // Tourist: My Bookings
        [Authorize(Roles = "Tourist,Admin,Agency")]
        public async Task<IActionResult> My()
        {
            var uid = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var list = await _ctx.Bookings
                .Include(b => b.TourSlot)!.ThenInclude(s => s.TourPackage)!.ThenInclude(p => p.Images)
                .Include(b => b.Payment)
                .Include(b => b.Feedback)
                .Where(b => b.UserId == uid)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            return View(list);
        }

        // Tourist: place booking
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Tourist,Admin,Agency")]
        public async Task<IActionResult> Create(int tourSlotId, int quantity = 1)
        {
            if (quantity < 1) quantity = 1;

            var uid = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var slot = await _ctx.TourSlots.Include(s => s.Bookings).Include(s => s.TourPackage)
                .FirstOrDefaultAsync(s => s.TourSlotId == tourSlotId);
            if (slot == null) return NotFound();

            var already = slot.Bookings.Sum(b => b.Quantity);
            if (slot.Capacity - already < quantity)
            {
                TempData["Error"] = "Not enough seats left for this slot.";
                return RedirectToAction("Details", "TourPackages", new { id = slot.TourPackageId });
            }

            _ctx.Bookings.Add(new Booking
            {
                TourSlotId = slot.TourSlotId,
                UserId = uid,
                Quantity = quantity,
                Status = BookingStatus.Pending
            });
            await _ctx.SaveChangesAsync();

            TempData["Ok"] = "Booking request submitted. Waiting for payment confirmation.";
            return RedirectToAction(nameof(My));
        }

        // ADMIN: all bookings view with filter
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Admin(string filter = "pending")
        {
            var q = _ctx.Bookings
                .Include(b => b.User)
                .Include(b => b.Payment)
                .Include(b => b.TourSlot)!.ThenInclude(s => s.TourPackage)!.ThenInclude(p => p.Agency)
                .AsQueryable();

            q = filter.ToLower() switch
            {
                "confirmed" => q.Where(b => b.Status == BookingStatus.Confirmed),
                "completed" => q.Where(b => b.Status == BookingStatus.Completed),
                "all" => q,
                _ => q.Where(b => b.Status == BookingStatus.Pending)
            };

            ViewBag.Filter = filter.ToLower();
            return View(await q.OrderByDescending(b => b.CreatedAt).ToListAsync());
        }

        // AGENCY: only my packages' bookings (reuses Admin view)
        [Authorize(Roles = "Agency,Admin")]
        public async Task<IActionResult> Agency(string filter = "pending")
        {
            if (User.IsInRole("Admin")) return RedirectToAction(nameof(Admin), new { filter });

            var uid = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var q = _ctx.Bookings
                .Include(b => b.User)
                .Include(b => b.Payment)
                .Include(b => b.TourSlot)!.ThenInclude(s => s.TourPackage)!.ThenInclude(p => p.Agency)
                .Where(b => b.TourSlot!.TourPackage!.Agency.OwnerUserId == uid);

            q = filter.ToLower() switch
            {
                "confirmed" => q.Where(b => b.Status == BookingStatus.Confirmed),
                "completed" => q.Where(b => b.Status == BookingStatus.Completed),
                "all" => q,
                _ => q.Where(b => b.Status == BookingStatus.Pending)
            };

            ViewBag.Filter = filter.ToLower();
            return View("Admin", await q.OrderByDescending(b => b.CreatedAt).ToListAsync());
        }

        // ADMIN or owning Agency: mark paid -> confirm
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Agency,Admin")]
        public async Task<IActionResult> MarkPaid(int bookingId, decimal amount)
        {
            var b = await _ctx.Bookings
                .Include(x => x.Payment)
                .Include(x => x.TourSlot)!.ThenInclude(s => s.TourPackage)!.ThenInclude(p => p.Agency)
                .FirstOrDefaultAsync(x => x.BookingId == bookingId);
            if (b == null) return NotFound();

            if (!User.IsInRole("Admin"))
            {
                var uid = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                if (b.TourSlot!.TourPackage!.Agency.OwnerUserId != uid) return Forbid();
            }

            b.Payment ??= new Payment { BookingId = b.BookingId };
            b.Payment.Amount = amount;
            b.Payment.Status = PaymentStatus.Paid;
            b.Payment.PaidAt = DateTime.UtcNow;

            b.Status = BookingStatus.Confirmed;
            await _ctx.SaveChangesAsync();

            TempData["Ok"] = "Payment marked Paid. Booking confirmed.";
            return Redirect(Request.Headers["Referer"].ToString());
        }

        // ADMIN or owning Agency: mark completed
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Agency,Admin")]
        public async Task<IActionResult> Complete(int bookingId)
        {
            var b = await _ctx.Bookings
                .Include(x => x.TourSlot)!.ThenInclude(s => s.TourPackage)!.ThenInclude(p => p.Agency)
                .FirstOrDefaultAsync(x => x.BookingId == bookingId);
            if (b == null) return NotFound();

            if (!User.IsInRole("Admin"))
            {
                var uid = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                if (b.TourSlot!.TourPackage!.Agency.OwnerUserId != uid) return Forbid();
            }

            b.Status = BookingStatus.Completed;
            await _ctx.SaveChangesAsync();

            TempData["Ok"] = "Booking marked Completed.";
            return Redirect(Request.Headers["Referer"].ToString());
        }
    }
}
