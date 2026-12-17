using System;
using System.Collections.Generic;
using System.Text;

namespace WeatherStation.Models;

public class ForecastItem
{
    public string Date { get; set; } = "";

    public double MaxTemperature { get; set; }

    public double MinTemperature { get; set; }

    public int RainProbability { get; set; }
}
