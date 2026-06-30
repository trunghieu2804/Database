using System;
using System.Collections.Generic;
using System.Linq;

namespace MediatorDesignPattern1;

/// <summary>
/// In an airport, the control tower (the mediator) ensures that planes don’t land on the same runway simultaneously. 
/// Instead of planes communicating directly with each other, the control tower manages their landing times and runways.
/// </summary>

//Mediator Interface
public interface IControlTower
{
    void RegisterRunway(Runway runway);
    bool RequestLandingPermission(Airplane airplane);
    void ReleaseRunway(Runway runway);
}

//Concrete Mediator (Control Tower)
public class ControlTower : IControlTower
{
    private List<Runway> _availableRunways = new List<Runway>();

    public void RegisterRunway(Runway runway)
    {
        _availableRunways.Add(runway);
    }

    public bool RequestLandingPermission(Airplane airplane)
    {
        if (_availableRunways.Any())
        {
            var assignedRunway = _availableRunways.First();
            _availableRunways.Remove(assignedRunway);
            airplane.AssignRunway(assignedRunway);
            return true;
        }
        return false; // No available runways
    }

    public void ReleaseRunway(Runway runway)
    {
        _availableRunways.Remove(runway);
    }
}

//Colleague Classes(Airplane and Runway)
public class Airplane
{
    private readonly IControlTower _controlTower;
    public string FlightNumber { get; }

    public Airplane(string flightNumber, IControlTower controlTower)
    {
        FlightNumber = flightNumber;
        _controlTower = controlTower;
    }

    public void RequestLanding()
    {
        if (_controlTower.RequestLandingPermission(this))
        {
            Console.WriteLine($"Airplane {FlightNumber} is landing.");
        }
        else
        {
            Console.WriteLine($"Airplane {FlightNumber} is waiting for an available runway.");
        }
    }

    public void AssignRunway(Runway runway)
    {
        Console.WriteLine($"Airplane {FlightNumber} assigned to runway {runway.Id}.");
    }
}

public class Runway
{
    public string Id { get; }

    public Runway(string id)
    {
        Id = id;
    }
}

// Testing the Mediator Design Pattern
// Client Code
public class Client
{
    public static void Main1()
    {
        IControlTower controlTower = new ControlTower();

        // Register two runways
        controlTower.RegisterRunway(new Runway("R1"));
        controlTower.RegisterRunway(new Runway("R2"));

        var airplane1 = new Airplane("FL123", controlTower);
        var airplane2 = new Airplane("FL456", controlTower);

        airplane1.RequestLanding();
        airplane2.RequestLanding();

        // Only one plane should land as we only have one runway. 
        // The other should wait for an available runway.

        Console.ReadKey();
    }
}