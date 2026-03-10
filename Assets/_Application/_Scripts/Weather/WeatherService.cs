using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class WeatherService : IWeatherService
{
    private const string ForecastUrl = "https://api.weather.gov/gridpoints/TOP/32,81/forecast";

    public async Task<WeatherInfo> GetCurrentWeatherAsync(CancellationToken cancellationToken)
    {
        var json = await UnityWebRequestExtensions.GetTextAsync(ForecastUrl, cancellationToken);
        var response = JsonUtility.FromJson<WeatherForecastResponse>(json);

        if (response == null || response.properties == null || response.properties.periods == null || response.properties.periods.Length == 0)
        {
            throw new Exception("Weather response does not contain forecast periods.");
        }

        var period = response.properties.periods[0];

        return new WeatherInfo
        {
            IconUrl = period.icon,
            Label = $"Сегодня - {period.temperature}{period.temperatureUnit}"
        };
    }
}

