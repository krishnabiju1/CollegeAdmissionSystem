using AdmissionSystem.Data;
using AdmissionSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace AdmissionSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
            return RedirectToAction("Apply", "Admission", new { id = student.StudentId });
        }
    }
}