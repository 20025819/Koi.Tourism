using Koi.Tourism.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Koi.Tourism.Controllers
{
    [Authorize(Roles = "Admin,Agency")]
    public class ReportsController : Controller
    {
        private readonly AppDbContext _ctx;
        public ReportsController(AppDbContext ctx) => _ctx = ctx;

        public async Task<IActionResult> BookingActivity(DateTime? from, DateTime? to)
        {
            var start = from ?? DateTime.UtcNow.AddMonths(-1);
            var end = to ?? DateTime.UtcNow;

            var data = await _ctx.Bookings
                .Where(b => b.CreatedAt >= start && b.CreatedAt <= end)
                .Select(b => new {
                    Date = b.CreatedAt.Date,
                    Package = b.TourSlot!.TourPackage!.Title,
                    Quantity = b.Quantity,
                    Revenue = (b.Payment != null && b.Payment.Status == PaymentStatus.Paid) ? b.Payment.Amount : 0
                })
                .ToListAsync();

            var grouped = data
                .GroupBy(x => x.Date)
                .Select(g => new ReportVm { Date = g.Key, TotalBookings = g.Sum(x => x.Quantity), TotalRevenue = g.Sum(x => x.Revenue) })
                .OrderBy(x => x.Date)
                .ToList();

            return View(grouped);
        }
    }

    public class ReportVm
    {
        public DateTime Date { get; set; }
        public int TotalBookings { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
