using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TMCEnrollmentSystem.Models;

namespace TMCEnrollmentSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // -------------------------------
        // Landing Page / Unang Dashboard
        // -------------------------------
        public IActionResult Index()
        {
            // Papunta sa Index.cshtml kung saan makikita ang options:
            // Login o Mag-enroll
            return View();
        }

        // -------------------------------
        // Admin Dashboard
        // -------------------------------
        [Authorize(Roles = "Admin")]
        public IActionResult AdminDashboard()
        {
            return View("~/Views/Admin/AdminDashboard.cshtml");
        }

        // -------------------------------
        // User Dashboard (redirect sa StudentController)
        // -------------------------------
        [Authorize(Roles = "User")]
        public IActionResult UserDashboard()
        {
            // Redirect sa StudentController.UserDashboard para consistent
            return RedirectToAction("UserDashboard", "Student");
        }

        // -------------------------------
        // Optional / Future Pages
        // -------------------------------
        public IActionResult Student() => View();
        public IActionResult Instructor() => View();
        public IActionResult Privacy() => View();

        // -------------------------------
        // Error Page
        // -------------------------------
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
