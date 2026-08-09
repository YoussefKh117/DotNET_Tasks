using Lab15_StudentPortalWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab15_StudentPortalWeb.Controllers
{
    public class StudentsController : Controller
    {
        private readonly StudentPortalContext _context;

        public StudentsController(StudentPortalContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var students = await _context.Students
                .Where(s => s.YearOfStudy <= 4 && s.Gpa >= 3.5)
                .OrderBy(s => s.FullName)
                .ToListAsync();

            return View(students);
        }

        public async Task<IActionResult> Top(int count)
        {
            var students = await _context.Students
                .OrderByDescending(s => s.Gpa)
                .Take(count)
                .ToListAsync();

            return View("Index", students);
        }

        public async Task<IActionResult> Intake(string code)
        {
            var students = await _context.Students.ToListAsync();
            return View("Index", students);
        }

        [Route("about/youssef")] 
        public async Task<IActionResult> About([FromQuery] double? minGpa)
        {
            double gpa = minGpa ?? 3.5;

            var students = await _context.Students
                .Where(s => s.Gpa >= gpa)
                .OrderBy(s => s.FullName)
                .ToListAsync();

            return View("Index", students);
        }
    }
}