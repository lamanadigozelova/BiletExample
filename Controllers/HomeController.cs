using Bilet15Exam.DAL;
using Bilet15Exam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bilet15Exam.Controllers
{
    public class HomeController : Controller
    {
        public readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List <Slide> slides = await _context.Slides.ToListAsync();
            return View(slides);
        }
    }
}
