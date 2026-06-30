using System;
using System.Net.Http;

namespace RemoteProxyDesignPattern2;

/// <summary>
/// Imagine you have a weather service that provides current weather information for any city. 
/// This service is hosted remotely and exposes an API for consumers.
///
/// This pattern is common in many modern applications, especially those consuming microservices, third-party APIs, or cloud-based services. 
/// It abstracts away the remote communication details and provides the client with a more straightforward, object-oriented interface.
/// 
/// </summary>

//Subject Interface
public interface IWeatherService
{
    string GetCurrentWeather(string city);
}

//Remote Proxy:
//This will interact with the remote weather service using an HTTP client.
public class WeatherServiceProxy : IWeatherService
{
    private readonly HttpClient _httpClient;
    private const string baseUrl = "https://weatherapi.example.com";

    public WeatherServiceProxy()
    {
        _httpClient = new HttpClient();
    }

    public string GetCurrentWeather(string city)
    {
        var response = _httpClient.GetStringAsync($"{baseUrl}/current?city={city}").Result;
        return response; // This might return a JSON string which can be further deserialized.
    }
}

// Testing Remote Proxy Design Pattern
public class Program
{
    public static void Main1()
    {
        IWeatherService weatherService = new WeatherServiceProxy();
        string weather = weatherService.GetCurrentWeather("London");
        Console.WriteLine($"Current weather in London: {weather}");
        Console.ReadKey();
    }
}