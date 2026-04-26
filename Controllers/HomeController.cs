using System.Diagnostics;
using durjaven.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using durjaven.Data;
using durjaven.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace durjaven.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly SiteDbContext _context;
        private readonly UserManager<siteUser> _userManager;

        public HomeController(ILogger<HomeController> logger, SiteDbContext context, UserManager<siteUser> userManager)
        {
            _logger = logger;
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin"))
            {
                ViewBag.UserCount = (await _userManager.GetUsersInRoleAsync("User")).Count;
                ViewBag.EquipmentCount = await _context.EquipmentItems.CountAsync();
                ViewBag.RequestCount = await _context.RentalRequests.CountAsync();
                ViewBag.PendingCount = await _context.RentalRequests.CountAsync(r => r.Status == Models.RentalRequest.RentalStatus.Pending);
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
