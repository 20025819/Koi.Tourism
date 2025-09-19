using Koi.Tourism.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Koi.Tourism.Controllers
{
    [Authorize(Roles = "Agency,Admin")]
    public class PaymentsController : Controller
    {
        private readonly AppDbContext _ctx;
        public PaymentsController(AppDbContext ctx) => _ctx = ctx;

        [HttpPost]
        public async Task<IActionResult> MarkPaid(int bookingId, string reference, decimal amount)
        {
            var b = await _ctx.Bookings.Include(x => x.Payment).Include(x => x.TourSlot).ThenInclude(s => s.TourPackage).FirstOrDefaultAsync(x => x.BookingId == bookingId);
            if (b == null) return NotFound();
            if (b.Payment == null) b.Payment = new Payment { BookingId = b.BookingId };
            b.Payment.Status = PaymentStatus.Paid;
            b.Payment.PaidAt = DateTime.UtcNow;
            b.Payment.Reference = reference;
            b.Payment.Amount = amount;
            b.Status = BookingStatus.Confirmed;
            await _ctx.SaveChangesAsync();
            return RedirectToAction("Manage", "TourPackages", new { id = b.TourSlot!.TourPackageId });
        }
    }
}
