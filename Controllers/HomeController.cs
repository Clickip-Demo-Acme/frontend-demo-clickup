using Microsoft.AspNetCore.Mvc;

namespace FrontendDemo.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return Content("Hello from Frontend Demo!");
        }
    }
}
