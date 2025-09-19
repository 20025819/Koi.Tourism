using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Koi.Tourism.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Koi.Tourism.Controllers
{
    [Authorize(Roles = "Agency,Admin")]
    public class AgenciesController : Controller
    {
        private readonly AppDbContext _ctx;
        public AgenciesController(AppDbContext ctx) => _ctx = ctx;

        public async Task<IActionResult> Index()
            => View(await _ctx.Agencies.ToListAsync());

        public async Task<IActionResult> My()
        {
            var uid = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var mine = await _ctx.Agencies.Where(a => a.OwnerUserId == uid).ToListAsync();
            return View(mine);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Agency model)
        {
            if (!ModelState.IsValid) return View(model);
            model.OwnerUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            _ctx.Agencies.Add(model);
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(My));
        }
    }
}
