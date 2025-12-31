using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;


namespace WebAppMvc.Controllers
{
    public class NotFoundController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

    }
}