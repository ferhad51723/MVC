using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;


namespace WebAppMVC.Controllers
{
    public class WishlistController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

    }
}