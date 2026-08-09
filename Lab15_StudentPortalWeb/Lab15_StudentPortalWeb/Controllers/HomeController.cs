using Lab15_StudentPortalWeb.Models;
using Lab15_StudentPortalWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab15_StudentPortalWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly StudentPortalContext _context;

        private readonly IYoussefStampService _stampService1;

        private readonly IYoussefStampService _stampService2;

        public HomeController(
            StudentPortalContext context,
            IYoussefStampService stampService1,
            IYoussefStampService stampService2)
        {
            _context = context;
            _stampService1 = stampService1;
            _stampService2 = stampService2;
        }

        public async Task<IActionResult> Index()
        {
            var students = await _context.Students
                .OrderBy(s => s.FullName)
                .ToListAsync();

            ViewBag.Owner = _stampService1.Owner;
            ViewBag.StampA = _stampService1.Stamp;
            ViewBag.StampB = _stampService2.Stamp;

            return View(students);
        }

        public IActionResult Privacy(string code)
        {
            ViewBag.Code = code;
            return View();
        }
    }
}