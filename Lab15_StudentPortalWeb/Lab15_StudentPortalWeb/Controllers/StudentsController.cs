using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab15_StudentPortalWeb.Models;
using System;
using System.Linq;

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
        // INDEX / ROSTER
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
        // DETAILS
        // =========================
        public async Task<IActionResult> Details(int id)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                return NotFound();

            return View(student);
        }

        // =========================
        // BY YEAR
        // =========================
        public async Task<IActionResult> ByYear(int year)
        {
            var students = await _context.Students
                .Where(s => s.YearOfStudy == year)
                .OrderBy(s => s.FullName)
                .ToListAsync();

            ViewData["Year"] = year;

            return View(students);
        }

        // =========================
        // HONOURS
        // =========================
        public async Task<IActionResult> Honours(string band)
        {
            if (string.IsNullOrWhiteSpace(band))
                return NotFound();

            IQueryable<Student> query = _context.Students;

            if (band.Equals("first", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(s => s.Gpa >= 3.5);
            }
            else if (band.Equals("second", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(s => s.Gpa >= 3.0 && s.Gpa < 3.5);
            }
            else if (band.Equals("pass", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(s => s.Gpa < 3.0);
            }
            else
            {
                return NotFound();
            }

            var students = await query
                .OrderBy(s => s.FullName)
                .ToListAsync();

            ViewData["Band"] = band.ToLowerInvariant();

            return View(students);
        }

        // =========================
        // SEARCH
        // =========================
        [Route("students/search")]
        public async Task<IActionResult> Searching([FromQuery] string name)
        {
            IQueryable<Student> query = _context.Students;

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(s => s.FullName.Contains(name));
            }

            var students = await query
                .OrderBy(s => s.FullName)
                .ToListAsync();

            ViewData["Name"] = name;

            return View(students);
        }

        // =========================
        // GET: EDIT
        // =========================
        [HttpGet]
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
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Student student)
        {
            if (id != student.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(student);

            _context.Students.Update(student);

            await _context.SaveChangesAsync();

            TempData["Message"] =
                $"Student {student.FullName} updated successfully";

            return RedirectToAction(nameof(Index));
        }

        // =========================
        // CREATE
        // =========================
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            if (!ModelState.IsValid)
                return View(student);

            _context.Students.Add(student);

            await _context.SaveChangesAsync();

            TempData["Message"] =
                $"{student.FullName} was Added";

            return RedirectToAction(nameof(Index));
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
            var students = await _context.Students
                .ToListAsync();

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