using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;


namespace WebAppMVC.Controllers
{
    public class SingleProductController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

}
}
