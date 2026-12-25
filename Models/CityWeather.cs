using System.Reflection.Metadata;

namespace WeatherMVC.Models
{
    public class CityWeather
    {
        public string CityUniqueCode { get; set; } = string.Empty;
        public string? CityName { get; set; } = string.Empty;
        public DateTime DateAndTime { get; set; }
        public int TemperatureFahrenheit { get; set; }

        public static List<CityWeather> WeatherData()
        {
            List<CityWeather> weatherData = new List<CityWeather>()
            {
                new CityWeather { CityUniqueCode = "LDN", CityName = "London", DateAndTime = Convert.ToDateTime("2030-01-01 8:00"),  TemperatureFahrenheit = 33 },
                new CityWeather { CityUniqueCode = "NYC", CityName = "New York City", DateAndTime = Convert.ToDateTime("2030-01-01 3:00"),  TemperatureFahrenheit = 60 },
                new CityWeather { CityUniqueCode = "PAR", CityName = "Paris", DateAndTime = Convert.ToDateTime("2030-01-01 9:00"),  TemperatureFahrenheit = 82 }
            };

            return weatherData;
        }
    }
}
