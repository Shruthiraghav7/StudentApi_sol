using StudentApi.DTO_s;
using System.Text.Json;

namespace StudentApi.Service
{
    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public WeatherService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;
        }
        public async Task<WeatherResponse> GetWeather(string city)
        {
            var apiKey =
          _config["WeatherApi:ApiKey"];

            var response =
                await _httpClient.GetAsync(
                    $"weather?q={city}&appid={apiKey}&units=metric");

            response.EnsureSuccessStatusCode();

            var json =
                await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<WeatherResponse>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

        }
    }
}
