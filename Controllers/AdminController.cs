using durjaven.Areas.Identity.Data;
using durjaven.Data;
using durjaven.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;


namespace durjaven.Controllers
{
    [Authorize(Roles = "Admin")]

    public class AdminController : Controller
    {
        private readonly UserManager<siteUser> _userManager;
        private readonly SiteDbContext _context;

        public AdminController(UserManager<siteUser> userManager, SiteDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }
        // GET: /Admin/Requests
        public async Task<IActionResult> Requests()
        {
            var requests = await _context.RentalRequests
                .Include(r => r.User)
                .Include(r => r.RentalRequestItems)
                    .ThenInclude(ri => ri.EquipmentItem)
                .ToListAsync();

            return View(requests);
        }

        // POST: /Admin/ChangeStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, RentalRequest.RentalStatus status)
        {
            var request = await _context.RentalRequests.FindAsync(id);
            if (request == null) return NotFound();

            request.Status = status;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Requests));
        }
        // GET: /Admin/Users
        public async Task<IActionResult> Users()
        {
            var users = await _userManager.GetUsersInRoleAsync("User");
            return View(users);
        }

        // GET: /Admin/CreateUser
        public IActionResult CreateUser() => View();

        // POST: /Admin/CreateUser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(string userName, string firstName, string lastName, string email, string password)
        {
            var user = new siteUser
            {
                UserName = userName,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
            };

            var result = await _userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "User");
                return RedirectToAction(nameof(Users));
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View();
        }

        public class CreateUserViewModel
        {
            [Required] public string UserName { get; set; } = string.Empty;
            [Required] public string FirstName { get; set; } = string.Empty;
            [Required] public string LastName { get; set; } = string.Empty;
            [Required][EmailAddress] public string Email { get; set; } = string.Empty;
            [Required][DataType(DataType.Password)] public string Password { get; set; } = string.Empty;
        }

        public async Task<IActionResult> EditUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(string id, string userName, string firstName, string lastName, string email)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            user.UserName = userName;
            user.Email = email;
            user.FirstName = firstName;
            user.LastName = lastName;

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
                return RedirectToAction(nameof(Users));

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(user);
        }

        // POST: /Admin/DeleteUser/id
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            await _userManager.DeleteAsync(user);
            return RedirectToAction(nameof(Users));
        }

    }

}