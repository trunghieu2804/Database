using System;
using System.Collections.Generic;

namespace MementoDesignPattern10;

/// <summary>
/// Imagine a smart thermostat where users can set the desired temperature. 
/// As they adjust it throughout the day, they might want to quickly revert to a previously set temperature if they feel uncomfortable.
/// </summary>

//TemperatureMemento - Captures the current state of the thermostat.
public class TemperatureMemento
{
    public double Temperature { get; }

    public TemperatureMemento(double temperature)
    {
        this.Temperature = temperature;
    }
}

//Thermostat - Represents the current state of the thermostat.
public class Thermostat
{
    public double Temperature { get; private set; }

    public void SetTemperature(double temperature)
    {
        this.Temperature = temperature;
    }

    public TemperatureMemento Save()
    {
        return new TemperatureMemento(Temperature);
    }

    public void Restore(TemperatureMemento memento)
    {
        Temperature = memento.Temperature;
    }
}

//ThermostatHistory - Manages and keeps track of saved temperature states.
public class ThermostatHistory
{
    private Stack<TemperatureMemento> _history = new Stack<TemperatureMemento>();

    public void SaveState(Thermostat thermostat)
    {
        _history.Push(thermostat.Save());
    }

    public TemperatureMemento Undo()
    {
        return _history.Count > 0 ? _history.Pop() : null;
    }
}

// Testing the Memento Design Pattern
// Client Code
public class Client
{
    public static void Main1()
    {
        Thermostat thermostat = new Thermostat();
        ThermostatHistory history = new ThermostatHistory();

        thermostat.SetTemperature(72.0);
        history.SaveState(thermostat);

        thermostat.SetTemperature(75.5);
        Console.WriteLine($"Current Temperature: {thermostat.Temperature}°F");
        // Outputs: Current Temperature: 75.5°F

        // User feels it's too warm and decides to revert to the previous temperature
        TemperatureMemento previousSetting = history.Undo();
        if (previousSetting != null)
            thermostat.Restore(previousSetting);

        Console.WriteLine($"After undo: {thermostat.Temperature}°F");
        // Outputs: After undo: 72.0°F

        Console.ReadKey();
    }
}