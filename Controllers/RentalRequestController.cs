using durjaven.Areas.Identity.Data;
using durjaven.Data;
using durjaven.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace durjaven.Controllers
{
    [Authorize(Roles = "User")]
    public class RentalRequestController : Controller
    {
        private readonly SiteDbContext _context;
        private readonly UserManager<siteUser> _userManager;

        public RentalRequestController(SiteDbContext context, UserManager<siteUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /RentalRequest/Create
        public async Task<IActionResult> Create()
        {
            var equipment = await _context.EquipmentItems.ToListAsync();
            var requestedDict = await _context.RentalRequestItems
           .Where(ri => ri.RentalRequest!.Status == RentalRequest.RentalStatus.Pending ||
                        ri.RentalRequest!.Status == RentalRequest.RentalStatus.Approved)
           .GroupBy(ri => ri.EquipmentItemId)
           .Select(g => new { Id = g.Key, Total = g.Sum(x => x.Quantity) })
           .ToDictionaryAsync(x => x.Id, x => x.Total);

            ViewBag.AvailableDict = requestedDict;
            return View(equipment);
        }

        // POST: /RentalRequest/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DateTime startDate, DateTime endDate, string? comment, List<int> equipmentIds, List<int> quantities)
        {
            if (equipmentIds == null || equipmentIds.Count == 0)
            {
                ModelState.AddModelError(string.Empty, "Изберете поне един артикул.");
                var equipment = await _context.EquipmentItems.ToListAsync();
                return View(equipment);
            }

            var userId = _userManager.GetUserId(User);

            var request = new RentalRequest
            {
                StartDate = startDate,
                EndDate = endDate,
                Comment = comment,
                Status = RentalRequest.RentalStatus.Pending,
                UserId = userId!,
            };

            for (int i = 0; i < equipmentIds.Count; i++)
            {
                var equipmentItem = await _context.EquipmentItems.FindAsync(equipmentIds[i]);

                // Сумирай вече заявените количества за този артикул (само Pending и Approved)
                var alreadyRequested = await _context.RentalRequestItems
                    .Where(ri => ri.EquipmentItemId == equipmentIds[i] &&
                           (ri.RentalRequest!.Status == RentalRequest.RentalStatus.Pending ||
                            ri.RentalRequest!.Status == RentalRequest.RentalStatus.Approved))
                    .SumAsync(ri => ri.Quantity);

                int available = equipmentItem!.AvailableQuantity - alreadyRequested;

                if (quantities[i] > available || quantities[i] < 1)
                {
                    ModelState.AddModelError(string.Empty,
                        $"'{equipmentItem.Name}' — налични само {available} бройки.");
                    var equipment = await _context.EquipmentItems.ToListAsync();
                    return View(equipment);
                }

                request.RentalRequestItems.Add(new RentalRequestItem
                {
                    EquipmentItemId = equipmentIds[i],
                    Quantity = quantities[i],
                });
            }

            _context.RentalRequests.Add(request);
            await _context.SaveChangesAsync();


            return RedirectToAction(nameof(MyRequests));
        }

        // GET: /RentalRequest/MyRequests
        public async Task<IActionResult> MyRequests()
        {
            var userId = _userManager.GetUserId(User);

            var requests = await _context.RentalRequests
                .Include(r => r.RentalRequestItems)
                    .ThenInclude(ri => ri.EquipmentItem)
                .Where(r => r.UserId == userId)
                .ToListAsync();

            return View(requests);
        }

        // POST: /RentalRequest/Delete/id
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);

            var request = await _context.RentalRequests
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId && r.Status == RentalRequest.RentalStatus.Pending);

            if (request == null) return NotFound();

            _context.RentalRequests.Remove(request);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MyRequests));
        }
    }
}