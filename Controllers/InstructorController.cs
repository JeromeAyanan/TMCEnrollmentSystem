using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TMCEnrollmentSystem.Models;

namespace TMCEnrollmentSystem.Controllers
{
    [Authorize(Roles = "Instructor")]
    public class InstructorController : Controller
    {
        private readonly EnrollmentDb _db;
        public InstructorController(EnrollmentDb db) { _db = db; }

        public async Task<IActionResult> Index()
        {
            // list sections/subjects assigned (simplified)
            var sections = await _db.Sections.Include(s => s.Course).ToListAsync();
            return View(sections);
        }

        // Grade entry
        [HttpGet] public IActionResult EnterGrade(int subjectId) => View();
        [HttpPost]
        public async Task<IActionResult> EnterGrade(Grade grade)
        {
            if (!ModelState.IsValid) return View(grade);
            _db.Grades.Add(grade);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
