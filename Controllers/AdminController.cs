using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TMCEnrollmentSystem.Models;

namespace TMCEnrollmentSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly EnrollmentDb _db;
        private readonly UserManager<ApplicationUser> _userManager;
        public AdminController(EnrollmentDb db, UserManager<ApplicationUser> um)
        {
            _db = db; _userManager = um;
        }

        public async Task<IActionResult> Index()
        {
            var courses = await _db.Courses.ToListAsync();
            return View(courses);
        }

        // CRUD: Courses - Create
        [HttpGet] public IActionResult CreateCourse() => View();
        [HttpPost]
        public async Task<IActionResult> CreateCourse(Course model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.Courses.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Manage users: list
        public async Task<IActionResult> Users()
        {
            var users = await _userManager.Users.ToListAsync();
            return View(users);
        }

        // Edit user role
        [HttpGet]
        public async Task<IActionResult> EditUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            var roles = await _userManager.GetRolesAsync(user);
            ViewBag.Roles = new[] { "Admin", "Instructor", "User" };
            return View((user, roles));
        }

        [HttpPost]
        public async Task<IActionResult> EditUser(string id, string role)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRoleAsync(user, role);

            user.RoleName = role;
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Users));
        }

        // Additional CRUD methods (EditCourse, DeleteCourse...) should be implemented similarly.
    }
}
