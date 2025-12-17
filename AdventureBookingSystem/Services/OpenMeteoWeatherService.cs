using AdventureBookingSystem.Services.IServices;
using Domain.Models;

public class OpenMeteoWeatherService : IWeatherService
{
    private readonly HttpClient _httpClient;

    public OpenMeteoWeatherService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<WeatherResult> CheckWeatherAsync(DateTime date, string location)
    {
        // Get Latitude & Longitude from location
        var geoResponse = await _httpClient.GetFromJsonAsync<GeoResponse>(
            $"https://geocoding-api.open-meteo.com/v1/search?name={location}&count=1");

        if (geoResponse?.Results == null || !geoResponse.Results.Any())
        {
            return new WeatherResult
            {
                IsGood = false,
                Summary = "Invalid location"
            };
        }

        var lat = geoResponse.Results[0].Latitude;
        var lon = geoResponse.Results[0].Longitude;

        // Fetch weather forecast
        var weatherResponse = await _httpClient.GetFromJsonAsync<WeatherApiResponse>(
            $"https://api.open-meteo.com/v1/forecast" +
            $"?latitude={lat}&longitude={lon}" +
            $"&daily=temperature_2m_max,precipitation_sum,windspeed_10m_max" +
            $"&timezone=auto");

        if (weatherResponse?.Daily == null || weatherResponse.Daily.TemperatureMax == null || weatherResponse.Daily.Precipitation == null || weatherResponse.Daily.WindSpeed == null)
        {
            return new WeatherResult
            {
                IsGood = false,
                Summary = "Incomplete weather data received"
            };
        }


        var index = weatherResponse.Daily.Time
            .FindIndex(d => d.Date == date.Date);

        if (index == -1)
        {
            return new WeatherResult
            {
                IsGood = false,
                Summary = "Weather data not available for selected date"
            };
        }


        var temp = weatherResponse.Daily.TemperatureMax[index];
        var rain = weatherResponse.Daily.Precipitation[index];
        var wind = weatherResponse.Daily.WindSpeed[index];

        //  Business Rules
        bool isGoodWeather =
            rain == 0 &&
            wind < 40 &&
            temp > 5;

        return new WeatherResult
        {
            IsGood = isGoodWeather,
            Summary = $"Temp: {temp}°C, Rain: {rain}mm, Wind: {wind} km/h"
        };
    }
}
