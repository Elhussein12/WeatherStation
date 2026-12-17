using System.Text.Json;
using WeatherStation.Models;

namespace WeatherStation.Services;

public class WeatherService
{
    private static readonly HttpClient client = new HttpClient();

    public async Task<WeatherResponse?> GetWeatherAsync(
        double latitude, double longitude)
    {
        string url =
            $"https://api.open-meteo.com/v1/forecast" +
            $"?latitude={latitude}" +
            $"&longitude={longitude}" +
            $"&current=temperature_2m,relative_humidity_2m,apparent_temperature,precipitation,weather_code,wind_speed_10m" +
            $"&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max" +
            $"&timezone=auto&forecast_days=5";

        HttpResponseMessage response = await client.GetAsync(url);

        response.EnsureSuccessStatusCode();

        string json = await response.Content.ReadAsStringAsync();

        WeatherResponse? weather =
            JsonSerializer.Deserialize<WeatherResponse>(json);

        return weather;
    }
}
