using AdmissionSystem.Data;
using AdmissionSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace AdmissionSystem.Controllers
{
    public class AdmissionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdmissionController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Apply(int id)
        {
            ViewBag.StudentId = id;
            ViewBag.Courses = _context.Courses.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Apply(Admission admission)
        {
            admission.Status = "Pending";
            _context.Admissions.Add(admission);
            _context.SaveChanges();
            return RedirectToAction("Status");
        }

        public IActionResult Status()
        {
            return View(_context.Admissions.ToList());
        }
    }
}
