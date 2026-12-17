using System.Text.Json.Serialization;

namespace WeatherStation.Models;

public class WeatherResponse
{
    [JsonPropertyName("current")]
    public CurrentWeather? Current { get; set; }

    [JsonPropertyName("daily")]
    public DailyWeather? Daily { get; set; }
}

public class CurrentWeather
{
    [JsonPropertyName("temperature_2m")]
    public double Temperature { get; set; }

    [JsonPropertyName("relative_humidity_2m")]
    public int Humidity { get; set; }

    [JsonPropertyName("apparent_temperature")]
    public double FeelsLike { get; set; }

    [JsonPropertyName("precipitation")]
    public double Precipitation { get; set; }

    [JsonPropertyName("weather_code")]
    public int WeatherCode { get; set; }

    [JsonPropertyName("wind_speed_10m")]
    public double WindSpeed { get; set; }
}

public class DailyWeather
{
    [JsonPropertyName("time")]
    public List<string>? Dates { get; set; }

    [JsonPropertyName("temperature_2m_max")]
    public List<double>? MaxTemperatures { get; set; }

    [JsonPropertyName("temperature_2m_min")]
    public List<double>? MinTemperatures { get; set; }

    [JsonPropertyName("precipitation_probability_max")]
    public List<int>? RainProbability { get; set; }
}
