using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppMvc.Services.IServices;

namespace WebAppMvc.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductService _service;
        public HomeController(IProductService service)
        {
            _service = service;
        }
        public IActionResult Index()
        {
            var sliderProducts = _service.GetLastFiveProducts();
            return View(sliderProducts);
        }
    }
}


