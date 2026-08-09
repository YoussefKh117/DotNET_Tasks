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

        // =========================
        // INDEX
        // =========================
        public async Task<IActionResult> Index()
        {
            var students = await _context.Students
                .Where(s => s.YearOfStudy <= 4 && s.Gpa >= 3.5)
                .OrderBy(s => s.FullName)
                .ToListAsync();

            return View(students);
        }

        // =========================
        // TOP
        // =========================
        public async Task<IActionResult> Top(int count)
        {
            var students = await _context.Students
                .OrderByDescending(s => s.Gpa)
                .Take(count)
                .ToListAsync();

            return View("Index", students);
        }

        // =========================
        // INTAKE
        // =========================
        public async Task<IActionResult> Intake(string code)
        {
            var students = await _context.Students.ToListAsync();
            return View("Index", students);
        }

        // =========================
        // ABOUT
        // =========================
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

        // =========================
        // GET: EDIT
        // =========================
        public async Task<IActionResult> Edit(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
                return NotFound();

            return View(student);
        }

        // =========================
        // POST: EDIT
        // =========================
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Student student)
        {
            if (id != student.Id || !ModelState.IsValid)
            {
                return View(student);
            }

            _context.Students.Update(student);
            await _context.SaveChangesAsync();

            TempData["Message"] = $"Student {student.FullName} updated successfully";

            return RedirectToAction("YoussefConfirmed", new { id = student.Id });
        }

        // =========================
        // CREATE
        // =========================
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Students.Add(student);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(student);
        }

        // =========================
        // PART E 
        // =========================
        public async Task<IActionResult> YoussefConfirmed(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
                return NotFound();

            return View("Details", student);
        }
    }
}