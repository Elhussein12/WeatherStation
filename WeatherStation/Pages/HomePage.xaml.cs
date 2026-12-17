using WeatherStation.Services;
using WeatherStation.Models;

namespace WeatherStation.Pages;

public partial class HomePage : ContentPage
{
    private readonly WeatherService weatherService = new WeatherService();
    private readonly FavouriteService favouriteService =
    new FavouriteService();

    public HomePage()
    {
        InitializeComponent();

        CityPicker.Items.Add("Galway");
        CityPicker.Items.Add("Dublin");
        CityPicker.Items.Add("Cork");
        CityPicker.Items.Add("London");
        CityPicker.Items.Add("Paris");

        CityPicker.SelectedIndex = 0;
        LoadFavourites();
    }
    private async void LoadFavourites()
    {
        List<string> favourites =
            await favouriteService.GetFavouritesAsync();

        FavouriteList.ItemsSource = favourites;
    }
    private string GetWeatherCondition(int code)
    {
        return code switch
        {
            0 => "Clear Sky ☀️",
            1 => "Mainly Clear 🌤️",
            2 => "Partly Cloudy ⛅",
            3 => "Overcast ☁️",
            45 or 48 => "Foggy 🌫️",
            51 or 53 or 55 => "Drizzle 🌦️",
            61 or 63 or 65 => "Rain 🌧️",
            71 or 73 or 75 => "Snow ❄️",
            80 or 81 or 82 => "Rain Showers 🌧️",
            95 or 96 or 99 => "Thunderstorm ⛈️",
            _ => "Unknown Condition"
        };
    }
    private async void FavouriteButton_Clicked(object sender, EventArgs e)
    {
        if (CityPicker.SelectedItem == null)
        {
            await DisplayAlert("Error", "Please select a city", "OK");
            return;
        }

        string city = CityPicker.SelectedItem.ToString()!;

        List<string> favourites =
            await favouriteService.GetFavouritesAsync();

        if (favourites.Contains(city))
        {
            await DisplayAlert("Favourite", "This city is already saved!", "OK");
            return;
        }

        favourites.Add(city);

        await favouriteService.SaveFavouritesAsync(favourites);
        FavouriteList.ItemsSource = null;
        FavouriteList.ItemsSource = favourites;

        await DisplayAlert("Success", city + " added to favourites!", "OK");
    }
    private void FavouriteList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is string selectedCity)
        {
            CityPicker.SelectedItem = selectedCity;
        }
    }

    private async void WeatherButton_Clicked(object sender, EventArgs e)
    {
        if (CityPicker.SelectedItem == null)
        {
            await DisplayAlert("Error", "Please select a city", "OK");
            return;
        }

        string city = CityPicker.SelectedItem.ToString()!;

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

        try
        {
            WeatherButton.IsEnabled = false;
            WeatherButton.Text = "Loading...";

            var weather = await weatherService.GetWeatherAsync(
                latitude, longitude);

            if (weather?.Current == null)
            {
                await DisplayAlert("Error", "No weather data found", "OK");
                return;
            }

            CityLabel.Text = city;

            TemperatureLabel.Text =
                $"Temperature: {weather.Current.Temperature} °C";
            ForecastList.ItemsSource = null;

            var forecastItems = new List<ForecastItem>();

            for (int i = 0; i < 5; i++)
            {
                forecastItems.Add(new ForecastItem
                {
                    Date = weather.Daily!.Dates![i],
                    MaxTemperature = weather.Daily.MaxTemperatures![i],
                    MinTemperature = weather.Daily.MinTemperatures![i],
                    RainProbability = weather.Daily.RainProbability![i]
                });
            }

            ForecastList.ItemsSource = forecastItems;

            WindLabel.Text =
                $"Wind Speed: {weather.Current.WindSpeed} km/h";

            ConditionLabel.Text =
    $"Condition: {GetWeatherCondition(weather.Current.WeatherCode)}";

            HumidityLabel.Text =
                $"Humidity: {weather.Current.Humidity}%";

        }
        catch (Exception)
        {
            await DisplayAlert(
                "Connection Error",
                "Could not retrieve weather data. Please try again.",
                "OK");
        }
        finally
        {
            WeatherButton.IsEnabled = true;
            WeatherButton.Text = "Get Weather";
        }
    }
}