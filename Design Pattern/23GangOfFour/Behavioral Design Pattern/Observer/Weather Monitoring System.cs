using System;
using System.Collections.Generic;

namespace ObserverDesignPattern3;

/// <summary>
///  WeatherStation (subject) will provide updates about the weather, and multiple Display units (observers), like CurrentConditionsDisplay, ForecastDisplay, etc., will update themselves based on the data received.
/// </summary>


public class Program
{
    public static void Main1()
    {
        WeatherStation weatherStation = new WeatherStation();
        CurrentConditionsDisplay currentDisplay = new CurrentConditionsDisplay();
        ForecastDisplay forecastDisplay = new ForecastDisplay();

        weatherStation.RegisterObserver(currentDisplay);
        weatherStation.RegisterObserver(forecastDisplay);

        weatherStation.SetMeasurements(25, 65, 1012);
        weatherStation.SetMeasurements(22, 70, 995);
        Console.ReadKey();
    }
}

// Observer Interface
public interface IDisplayObserver
{
    void Update(float temperature, float humidity, float pressure);
}

// Subject Interface
public interface IWeatherSubject
{
    void RegisterObserver(IDisplayObserver observer);
    void RemoveObserver(IDisplayObserver observer);
    void NotifyObservers();
}

// Concrete Subject
public class WeatherStation : IWeatherSubject
{
    private List<IDisplayObserver> _observers;
    private float _temperature;
    private float _humidity;
    private float _pressure;

    public WeatherStation()
    {
        _observers = new List<IDisplayObserver>();
    }

    public void RegisterObserver(IDisplayObserver observer)
    {
        _observers.Add(observer);
    }

    public void RemoveObserver(IDisplayObserver observer)
    {
        _observers.Remove(observer);
    }

    public void NotifyObservers()
    {
        foreach (var observer in _observers)
        {
            observer.Update(_temperature, _humidity, _pressure);
        }
    }

    public void MeasurementsChanged()
    {
        NotifyObservers();
    }

    public void SetMeasurements(float temperature, float humidity, float pressure)
    {
        _temperature = temperature;
        _humidity = humidity;
        _pressure = pressure;
        MeasurementsChanged();
    }
}

// Concrete Observer
public class CurrentConditionsDisplay : IDisplayObserver
{
    public void Update(float temperature, float humidity, float pressure)
    {
        Console.WriteLine($"Current Conditions: {temperature}°C and {humidity}% humidity");
    }
}

public class ForecastDisplay : IDisplayObserver
{
    public void Update(float temperature, float humidity, float pressure)
    {
        Console.WriteLine($"Forecast: {(pressure < 1000 ? "Rain" : "Sunny")} with {temperature}°C");
    }
}