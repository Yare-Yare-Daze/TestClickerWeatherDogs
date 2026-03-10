using System;
using System.Threading.Tasks;

[Serializable]
public class WeatherForecastResponse
{
    public WeatherForecastProperties properties;
}

[Serializable]
public class WeatherForecastProperties
{
    public WeatherPeriod[] periods;
}

[Serializable]
public class WeatherPeriod
{
    public string name;
    public int temperature;
    public string temperatureUnit;
    public string icon;
}

public struct WeatherInfo
{
    public string IconUrl;
    public string Label;
}

public interface IWeatherService
{
    Task<WeatherInfo> GetCurrentWeatherAsync(System.Threading.CancellationToken cancellationToken);
}

