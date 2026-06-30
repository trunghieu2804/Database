using System;
using System.Collections.Generic;
using System.Threading;
namespace CacheProxyDesignPattern3;

/// <summary>
/// Imagine you’re developing an application where users can request the current weather information for a particular city. 
/// The application fetches this data from a remote weather API. 
/// Each API call could have latency and be rate-limited or charged based on the number of requests. 
/// It’s reasonable to cache the weather information briefly, as it doesn’t change every second and can be considered “good enough” for most user-facing applications for a few minutes or even hours.
/// </summary>

public interface IWeatherService
{
    string GetWeather(string city);
}

public class RemoteWeatherService : IWeatherService
{
    public string GetWeather(string city)
    {
        // Simulate a delay for the external API call.
        Thread.Sleep(2000);
        Console.WriteLine($"Fetching weather data for {city} from remote API...");
        return $"{city}: 25°C, Sunny"; // A mock representation. In reality, we'd call an API here.
    }
}

public class CachedWeatherService : IWeatherService
{
    private readonly IWeatherService _service;
    private readonly Dictionary<string, (string weather, DateTime timestamp)> _cache = new Dictionary<string, (string, DateTime)>();
    private readonly TimeSpan cacheDuration = TimeSpan.FromMinutes(10);

    public CachedWeatherService(IWeatherService service)
    {
        _service = service;
    }

    public string GetWeather(string city)
    {
        if (_cache.ContainsKey(city))
        {
            var (weather, timestamp) = _cache[city];
            if (DateTime.UtcNow - timestamp < cacheDuration)
            {
                Console.WriteLine($"Returning cached weather data for {city}.");
                return weather;
            }
        }

        var freshWeather = _service.GetWeather(city);
        _cache[city] = (freshWeather, DateTime.UtcNow);
        return freshWeather;
    }
}

//Client Code
//Testing Cache Proxy Design Pattern
public class Program
{
    public static void Main1()
    {
        IWeatherService service = new CachedWeatherService(new RemoteWeatherService());

        Console.WriteLine(service.GetWeather("London")); // Fetches from remote API.
        Console.WriteLine(service.GetWeather("London")); // Returns from cache.
        Console.WriteLine(service.GetWeather("Paris"));  // Fetches from remote API.
        Console.ReadKey();
    }
}