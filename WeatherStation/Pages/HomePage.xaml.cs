namespace WeatherStation.Pages;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();

        CityPicker.Items.Add("Galway");
        CityPicker.Items.Add("Dublin");
        CityPicker.Items.Add("Cork");
        CityPicker.Items.Add("London");
        CityPicker.Items.Add("Paris");
    }
    private void WeatherButton_Clicked(object sender, EventArgs e)
{
    if (CityPicker.SelectedItem == null)
    {
        DisplayAlert("Error",
                     "Please select a city",
                     "OK");
        return;
    }

    CityLabel.Text = CityPicker.SelectedItem.ToString();
}
}