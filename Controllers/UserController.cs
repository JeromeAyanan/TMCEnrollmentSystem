using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TMCEnrollmentSystem.Models;

namespace TMCEnrollmentSystem.Controllers
{
    [Authorize(Roles = "User")]
    public class UserController : Controller
    {
        private readonly EnrollmentDb _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserController(EnrollmentDb db, UserManager<ApplicationUser> um)
        {
            _db = db; _userManager = um;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var enrollments = await _db.Enrollments
                                      .Include(e => e.Section).ThenInclude(s => s.Course)
                                      .Where(e => e.StudentId == user.UserId)
                                      .ToListAsync();
            return View(enrollments);
        }

        [HttpGet]
        public IActionResult Apply() => View();

        [HttpPost]
        public async Task<IActionResult> Apply(int sectionId)
        {
            var user = await _userManager.GetUserAsync(User);
            var enrollment = new Enrollment
            {
                StudentId = user.UserId,
                SectionId = sectionId,
                DateApplied = DateTime.UtcNow,
                Status = EnrollmentStatus.Pending
            };
            _db.Enrollments.Add(enrollment);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Upload Documents (basic skeleton)
        [HttpPost]
        public async Task<IActionResult> UploadDocument(int enrollmentId, IFormFile file, string docType)
        {
            if (file == null || file.Length == 0) return BadRequest("No file");

            var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploads, fileName);

            using (var stream = System.IO.File.Create(filePath))
            {
                await file.CopyToAsync(stream);
            }

            var doc = new Document
            {
                EnrollmentId = enrollmentId,
                FileName = file.FileName,
                FilePath = $"/uploads/{fileName}",
                UploadedAt = DateTime.UtcNow,
                DocumentType = docType
            };

            _db.Documents.Add(doc);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
