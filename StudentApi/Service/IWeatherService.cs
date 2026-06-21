using StudentApi.DTO_s;

namespace StudentApi.Service
{
    public interface IWeatherService
    {
        Task<WeatherResponse> GetWeather(string city);
    }
}
