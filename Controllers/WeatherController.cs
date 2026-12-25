using Microsoft.AspNetCore.Mvc;

namespace WeatherMVC.Controllers
{
    public class WeatherController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
