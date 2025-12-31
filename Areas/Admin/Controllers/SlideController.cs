using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppMvc.DAL;
using ProniaApp.Models;
using System.ComponentModel.DataAnnotations;
using WebAppMvc.Utilities.Extensions;
using WebAppMvc.Utilities.Enums;
using WebAppMvc.DAL.Context;

namespace ProniaApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SlideController : Controller
    {
        private readonly ProniaContext _context;
        private readonly IWebHostEnvironment _env;
        public SlideController(ProniaContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Slide> slides = await _context.Slides.ToListAsync();
            return View(slides);
        }
        public  IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Slide slide)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            if(!slide.Photo.ValidateType("image/"))
            {
                ModelState.AddModelError("Photo", "File type must be image");
                return View();
            }
            if(slide.Photo.ValidateSize(2,FileSize.MB))
            {
                ModelState.AddModelError("Photo", "Image size must be max 2MB");
                return View();
            }
            
            slide.Image = await slide.Photo.CreateFile(_env.WebRootPath,"assets","images","website-images");
            await _context.Slides.AddAsync(slide);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}