using Microsoft.AspNetCore.Mvc;
using WeatherMVC.Models;

namespace WeatherMVC.Controllers
{
    [Controller]
    public class WeatherController : Controller
    {
        [Route("/")]
        public IActionResult CitiesDetails()
        {
            ViewBag.Cities = CityWeather.WeatherData();

            return View();
        }
        [Route("/weather/{cityCode}")]
        public IActionResult City(string cityCode)
        {
            var city = CityWeather.WeatherData().Where(c => c.CityUniqueCode == cityCode).FirstOrDefault();

            return View(city);
        }
    }
}
