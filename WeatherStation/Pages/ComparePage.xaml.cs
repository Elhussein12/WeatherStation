using WeatherStation.Services;

namespace WeatherStation.Pages;

public partial class ComparePage : ContentPage
{
    private readonly WeatherService weatherService = new WeatherService();

    public ComparePage()
    {
        InitializeComponent();

        string[] cities = { "Galway", "Dublin", "Cork", "London", "Paris" };

        foreach (string city in cities)
        {
            FirstCityPicker.Items.Add(city);
            SecondCityPicker.Items.Add(city);
        }

        FirstCityPicker.SelectedIndex = 0;
        SecondCityPicker.SelectedIndex = 1;
    }

    private async void CompareButton_Clicked(object sender, EventArgs e)
    {
        if (FirstCityPicker.SelectedItem == null ||
            SecondCityPicker.SelectedItem == null)
        {
            await DisplayAlert("Error", "Please select two cities", "OK");
            return;
        }

        string firstCity = FirstCityPicker.SelectedItem.ToString()!;
        string secondCity = SecondCityPicker.SelectedItem.ToString()!;

        if (firstCity == secondCity)
        {
            await DisplayAlert("Error", "Please select two different cities", "OK");
            return;
        }

        CompareButton.IsEnabled = false;
        CompareButton.Text = "Loading...";

        try
        {
            var firstWeather = await GetCityWeather(firstCity);
            var secondWeather = await GetCityWeather(secondCity);

            if (firstWeather?.Current == null ||
                secondWeather?.Current == null)
            {
                await DisplayAlert("Error", "Weather data not found", "OK");
                return;
            }

            FirstCityName.Text = firstCity;
            FirstTemperature.Text =
                $"Temperature: {firstWeather.Current.Temperature} °C";
            FirstCondition.Text =
                $"Condition: {GetWeatherCondition(firstWeather.Current.WeatherCode)}";
            FirstHumidity.Text =
                $"Humidity: {firstWeather.Current.Humidity}%";
            FirstWind.Text =
                $"Wind Speed: {firstWeather.Current.WindSpeed} km/h";

            SecondCityName.Text = secondCity;
            SecondTemperature.Text =
                $"Temperature: {secondWeather.Current.Temperature} °C";
            SecondCondition.Text =
                $"Condition: {GetWeatherCondition(secondWeather.Current.WeatherCode)}";
            SecondHumidity.Text =
                $"Humidity: {secondWeather.Current.Humidity}%";
            SecondWind.Text =
                $"Wind Speed: {secondWeather.Current.WindSpeed} km/h";
        }
        catch (Exception)
        {
            await DisplayAlert(
                "Connection Error",
                "Could not retrieve weather data.",
                "OK");
        }
        finally
        {
            CompareButton.IsEnabled = true;
            CompareButton.Text = "Compare Weather";
        }
    }

    private async Task<WeatherStation.Models.WeatherResponse?> GetCityWeather(string city)
    {
        double latitude = 0;
        double longitude = 0;

        switch (city)
        {
            case "Galway":
                latitude = 53.2707;
                longitude = -9.0568;
                break;

            case "Dublin":
                latitude = 53.3498;
                longitude = -6.2603;
                break;

            case "Cork":
                latitude = 51.8985;
                longitude = -8.4756;
                break;

            case "London":
                latitude = 51.5072;
                longitude = -0.1276;
                break;

            case "Paris":
                latitude = 48.8566;
                longitude = 2.3522;
                break;
        }

        return await weatherService.GetWeatherAsync(latitude, longitude);
    }

    private string GetWeatherCondition(int code)
    {
        return code switch
        {
            0 => "Clear Sky",
            1 => "Mainly Clear",
            2 => "Partly Cloudy",
            3 => "Overcast",
            45 or 48 => "Foggy",
            51 or 53 or 55 => "Drizzle",
            61 or 63 or 65 => "Rain",
            71 or 73 or 75 => "Snow",
            80 or 81 or 82 => "Rain Showers",
            95 or 96 or 99 => "Thunderstorm",
            _ => "Unknown Condition"
        };
    }
}
