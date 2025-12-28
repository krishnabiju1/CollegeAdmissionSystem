using AdmissionSystem.Data;
using AdmissionSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace AdmissionSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Helper method to check session
        private bool IsAdminLoggedIn()
        {
            return !string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUsername"));
        }

        // Login page
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(Admin admin)
        {
            if (ModelState.IsValid)
            {
                var user = _context.Admins
                    .FirstOrDefault(a => a.Username == admin.Username && a.Password == admin.Password);

                if (user != null)
                {
                    HttpContext.Session.SetString("AdminUsername", user.Username);
                    return RedirectToAction("Dashboard");
                }

                ViewBag.Error = "Invalid username or password";
            }

            return View(admin);
        }

        // Dashboard page
        public IActionResult Dashboard()
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login");

            return View();
        }

        // Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // Manage Admissions
        public IActionResult ManageAdmissions()
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login");

            // Fetch admissions safely
            var admissions = _context.Admissions.ToList();
            return View(admissions);
        }

        // Approve admission
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Approve(int id)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login");

            // Using parameterized SQL
            var param = new SqlParameter("@AdmissionId", id);
            _context.Database.ExecuteSqlRaw("EXEC sp_ApproveAdmission @AdmissionId", param);

            return RedirectToAction("ManageAdmissions");
        }

        // Reject admission
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Reject(int id)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login");

            var param = new SqlParameter("@AdmissionId", id);
            _context.Database.ExecuteSqlRaw("EXEC sp_RejectAdmission @AdmissionId", param);

            return RedirectToAction("ManageAdmissions");
        }
    }
}

