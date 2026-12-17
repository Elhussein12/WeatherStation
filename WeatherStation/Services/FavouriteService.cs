using System;
using System.Collections.Generic;
using System.Text;

using System.Text.Json;
using WeatherStation.Models;

namespace WeatherStation.Services;

public class FavouriteService
{
    private readonly string filePath =
        Path.Combine(FileSystem.AppDataDirectory, "favourites.json");

    public async Task<List<string>> GetFavouritesAsync()
    {
        if (!File.Exists(filePath))
        {
            return new List<string>();
        }

        string json = await File.ReadAllTextAsync(filePath);

        FavouriteData? data =
            JsonSerializer.Deserialize<FavouriteData>(json);

        return data?.Cities ?? new List<string>();
    }

    public async Task SaveFavouritesAsync(List<string> cities)
    {
        FavouriteData data = new FavouriteData
        {
            Cities = cities
        };

        string json = JsonSerializer.Serialize(
            data,
            new JsonSerializerOptions { WriteIndented = true });

        await File.WriteAllTextAsync(filePath, json);
    }
}
