using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebAppMvc.Controllers
{
    public class ShopController : Controller
    {

        public IActionResult Index()
        {
            return View();
        }
    }
}