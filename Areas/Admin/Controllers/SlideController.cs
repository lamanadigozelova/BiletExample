using Bilet15Exam.DAL;
using Bilet15Exam.Models;
using Bilet15Exam.Utilities.Enums;
using Bilet15Exam.Utilities.Extentions;
using Bilet15Exam.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static System.Net.Mime.MediaTypeNames;

namespace Bilet15Exam.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SlideController : Controller
    {
        public readonly AppDbContext _context;
        public readonly IWebHostEnvironment _env;

        public SlideController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            List<Slide> slides = await _context.Slides.ToListAsync();
            return View(slides);
        }

        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateVM createVM)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            if (!createVM.Photo.ValidateType("image/"))
            {
                ModelState.AddModelError("Photo", "duzgun deyil");
                return View();
            }

            if (createVM.Photo.ValidateSize(2, FileSize.KB))
            {
                ModelState.AddModelError("Photo", " size duzgun deyil");
                return View();
            }

            Slide slide = new Slide
            {
                Name = createVM.Name,
                Image = await createVM.Photo.CreateFile(_env.WebRootPath, "assets", "images"),
                Job = createVM.Job,
                Description = createVM.Description
            };
            await _context.Slides.AddAsync(slide);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }


        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null || id < 0) return BadRequest();
            Slide slide = _context.Slides.FirstOrDefault(s => s.Id == id);
            if (slide == null) return NotFound();
            return View(slide);
        }


        public async Task<IActionResult> Delete(int? id)
        {

            if (id == null || id < 0) return BadRequest();
            Slide slide = _context.Slides.FirstOrDefault(s => s.Id == id);
            if (slide == null) return NotFound();

            slide.Image.DeleteFile(_env.WebRootPath, "assets", "images");
            _context.Slides.Remove(slide);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }



        public async Task<IActionResult> Update(int? id)
        {
            if (id == null || id < 0) return BadRequest();
            Slide slide = _context.Slides.FirstOrDefault(s => s.Id == id);
            if (slide == null) return NotFound();

            UpdateVM updateVM = new UpdateVM
            {
                Name = slide.Name,
                Image = slide.Image,
                Job = slide.Job,
                Description = slide.Description
            };
            return View(updateVM);
        }

        [HttpPost]
        public async Task<IActionResult> Update(int? id, UpdateVM updateVM)
        {

            if (id == null || id < 0) return BadRequest();
            Slide slide = _context.Slides.FirstOrDefault(s => s.Id == id);
            if (slide == null) return NotFound();


            if (updateVM.Photo != null)
            {
                if (!ModelState.IsValid)
                {
                    return View();
                }

                if (!updateVM.Photo.ValidateType("image/"))
                {
                    ModelState.AddModelError("Photo", "duzgun deyil");
                    return View();
                }

                if (updateVM.Photo.ValidateSize(2, FileSize.KB))
                {
                    ModelState.AddModelError("Photo", " size duzgun deyil");
                    return View();
                }
                slide.Image.DeleteFile(_env.WebRootPath, "assets", "images");
                slide.Image = await updateVM.Photo.CreateFile(_env.WebRootPath, "assets", "images");
            }
            slide.Name = updateVM.Name;
            slide.Description = updateVM.Description;
            slide.Job = updateVM.Job;
            return RedirectToAction(nameof(Index));
        }
    }
}
