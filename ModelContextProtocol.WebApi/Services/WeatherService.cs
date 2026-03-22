using ModelContextProtocol.WebApi.Models;

namespace ModelContextProtocol.WebApi.Services
{
    public class WeatherService
    {
        public List<WeatherModel> WeatherModels { get; set; } = new List<WeatherModel>
        {
            new WeatherModel { City = "Diyarbakır", Temprature = 25 },
            new WeatherModel { City = "İstanbul", Temprature = 18 },
            new WeatherModel { City = "Ankara", Temprature = 30}
        };

        public WeatherModel GetWeather(string city)
        {
            var model = WeatherModels.FirstOrDefault(w => w.City == city);
            if (model is null)
                throw new ArgumentNullException(nameof(city), $"Weather data for city '{city}' not found.");
            return model;
        }
    }
}
