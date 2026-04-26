using durjaven.Data;
using durjaven.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace durjaven.Controllers
{
    [Authorize]
    public class EquipmentController : Controller
    {
        private readonly SiteDbContext _context;

        public EquipmentController(SiteDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var items = _context.EquipmentItems.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                items = items.Where(e => e.Name.Contains(search));

            ViewBag.Search = search;
            return View(await items.ToListAsync());
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(EquipmentItem model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.EquipmentItems.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.EquipmentItems.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(EquipmentItem model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.EquipmentItems.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.EquipmentItems.FindAsync(id);
            if (item == null) return NotFound();

            _context.EquipmentItems.Remove(item);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}