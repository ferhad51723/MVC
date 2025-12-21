using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppMVC.Data;

namespace WebAppMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly Pronia _context;

        public HomeController(Pronia context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var sliders = await _context.Sliders.ToListAsync();

            return View(sliders);
        }
    }
}


