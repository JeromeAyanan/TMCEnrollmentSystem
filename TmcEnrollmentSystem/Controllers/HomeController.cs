using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using TMCEnrollmentSystem.Data;
using TMCEnrollmentSystem.Models;
using TMCEnrollmentSystem.ViewModels;
using System.Security.Claims;

namespace TMCEnrollmentSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IWebHostEnvironment _environment;

        public HomeController(ApplicationDbContext context,
                            UserManager<ApplicationUser> userManager,
                            SignInManager<ApplicationUser> signInManager,
                            IWebHostEnvironment environment)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
            _environment = environment;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    if (await _userManager.IsInRoleAsync(user, "Admin"))
                    {
                        return RedirectToAction("AdminDashboard");
                    }
                    else if (await _userManager.IsInRoleAsync(user, "Student"))
                    {
                        return RedirectToAction("StudentDashboard");
                    }
                }
            }
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FullName = model.FullName,
                    RoleName = "Student",
                    StudentId = GenerateStudentId(),
                    CreatedAt = DateTime.UtcNow
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Student");
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("StudentDashboard");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password,
                    model.RememberMe, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    var user = await _userManager.FindByEmailAsync(model.Email);
                    if (await _userManager.IsInRoleAsync(user, "Admin"))
                    {
                        return RedirectToAction("AdminDashboard");
                    }
                    return RedirectToAction("StudentDashboard");
                }

                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Student")]
        public async Task<IActionResult> StudentDashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var enrollment = await _context.Enrollments
                .Include(e => e.Section)
                .ThenInclude(s => s.Course)
                .Include(e => e.Documents)
                .FirstOrDefaultAsync(e => e.StudentId == user.StudentId);

            ViewBag.User = user;
            return View(enrollment);
        }

        [HttpGet]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> ApplyEnrollment()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var existingEnrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.StudentId == user.StudentId &&
                                         (e.Status == EnrollmentStatus.Pending ||
                                          e.Status == EnrollmentStatus.Approved));

            if (existingEnrollment != null)
            {
                TempData["Error"] = "You already have an active enrollment application.";
                return RedirectToAction("StudentDashboard");
            }

            var viewModel = new EnrollmentViewModel
            {
                AvailableSections = await _context.Sections  // Changed from Sections to AvailableSections
                    .Include(s => s.Course)
                    .ToListAsync()
            };

            return View(viewModel);
        }

        [HttpPost]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> ApplyEnrollment(EnrollmentViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            if (ModelState.IsValid)
            {
                var enrollment = new Enrollment
                {
                    StudentId = user.StudentId,
                    SectionId = model.SectionId,
                    DateApplied = DateTime.UtcNow,
                    Status = EnrollmentStatus.Pending
                };

                if (model.Documents != null && model.Documents.Any())
                {
                    foreach (var document in model.Documents)
                    {
                        if (document.Length > 0)
                        {
                            var uploadsFolder = Path.Combine(_environment.WebRootPath, "documents");
                            if (!Directory.Exists(uploadsFolder))
                                Directory.CreateDirectory(uploadsFolder);

                            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(document.FileName);
                            var filePath = Path.Combine(uploadsFolder, fileName);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await document.CopyToAsync(stream);
                            }

                            enrollment.Documents.Add(new Document
                            {
                                Name = document.FileName,
                                FilePath = fileName,
                                UploadDate = DateTime.UtcNow
                            });
                        }
                    }
                }

                _context.Enrollments.Add(enrollment);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Enrollment application submitted successfully!";
                return RedirectToAction("StudentDashboard");
            }

            model.AvailableSections = await _context.Sections.Include(s => s.Course).ToListAsync(); // Changed here too
            return View(model);
        }


        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminDashboard()
        {
            var pendingCount = await _context.Enrollments
                .CountAsync(e => e.Status == EnrollmentStatus.Pending);
            var totalStudents = await _userManager.GetUsersInRoleAsync("Student");
            var totalEnrollments = await _context.Enrollments.CountAsync();

            ViewBag.PendingCount = pendingCount;
            ViewBag.TotalStudents = totalStudents.Count;
            ViewBag.TotalEnrollments = totalEnrollments;

            return View();
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ManageEnrollments()
        {
            var enrollments = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Section)
                .ThenInclude(s => s.Course)
                .Include(e => e.Documents)
                .OrderByDescending(e => e.DateApplied)
                .ToListAsync();

            return View(enrollments);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateEnrollmentStatus(int id, EnrollmentStatus status)
        {
            var enrollment = await _context.Enrollments
                .Include(e => e.Student)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (enrollment == null)
            {
                return NotFound();
            }

            enrollment.Status = status;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Enrollment status updated to {status}";
            return RedirectToAction("ManageEnrollments");
        }

        [Authorize(Roles = "Admin,Student")]
        public async Task<IActionResult> EnrollmentDetails(int id)
        {
            var enrollment = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Section)
                .ThenInclude(s => s.Course)
                .Include(e => e.Documents)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (enrollment == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if (await _userManager.IsInRoleAsync(user, "Student") && enrollment.StudentId != user.StudentId)
            {
                return Forbid();
            }

            return View(enrollment);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ManageSections()
        {
            var sections = await _context.Sections
                .Include(s => s.Course)
                .Include(s => s.Enrollments)
                .ToListAsync();

            return View(sections);
        }

        private string GenerateStudentId()
        {
            return "STU" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }
    }
}

