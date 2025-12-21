using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;


namespace WebAppMVC.Controllers
{
    public class NotFoundController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

    }
}