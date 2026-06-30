using System;
using System.Collections.Generic;
using System.Linq;

namespace MediatorDesignPattern5;

/// <summary>
/// In a taxi dispatch system, drivers and passengers can communicate indirectly through the central system (Mediator). 
/// Passengers request rides, and available drivers get notified. Once a driver accepts, the passenger is notified.
/// </summary>

// Mediator
public interface IDispatchSystem
{
    void RegisterDriver(Driver driver);
    void RequestRide(Passenger passenger, string destination);
    void RideAccepted(Driver driver, Passenger passenger);
}

public class TaxiDispatch : IDispatchSystem
{
    private List<Driver> _availableDrivers = new List<Driver>();
    private Dictionary<Passenger, string> _waitingPassengers = new Dictionary<Passenger, string>();

    public void RegisterDriver(Driver driver)
    {
        if (!_availableDrivers.Contains(driver))
        {
            _availableDrivers.Add(driver);
            driver.SetMediator(this);
        }
    }

    public void RequestRide(Passenger passenger, string destination)
    {
        if (_availableDrivers.Any())
        {
            var driver = _availableDrivers.First();
            _waitingPassengers[passenger] = destination;
            driver.NotifyRideRequest(passenger, destination);
        }
    }

    public void RideAccepted(Driver driver, Passenger passenger)
    {
        if (_waitingPassengers.ContainsKey(passenger))
        {
            _availableDrivers.Remove(driver);
            _waitingPassengers.Remove(passenger);
            passenger.NotifyRideAccepted(driver);
        }
    }
}

// Colleagues
public class Driver
{
    public string Name { get; }
    private IDispatchSystem _mediator;

    public Driver(string name)
    {
        Name = name;
    }

    public void SetMediator(IDispatchSystem mediator)
    {
        _mediator = mediator;
    }

    public void NotifyRideRequest(Passenger passenger, string destination)
    {
        Console.WriteLine($"{Name} received ride request from {passenger.Name} to {destination}.");
        // When the driver accepts the ride
        _mediator.RideAccepted(this, passenger);
    }
}

public class Passenger
{
    public string Name { get; }
    private IDispatchSystem _mediator;

    public Passenger(string name, IDispatchSystem mediator)
    {
        Name = name;
        _mediator = mediator;
    }

    public void RequestRide(string destination)
    {
        _mediator.RequestRide(this, destination);
    }

    public void NotifyRideAccepted(Driver driver)
    {
        Console.WriteLine($"{Name}'s ride request has been accepted by {driver.Name}.");
    }
}

// Testing the Mediator Design Pattern
// Client Code
public class Client
{
    public static void Main1()
    {
        var dispatch = new TaxiDispatch();

        var driverJohn = new Driver("John");
        dispatch.RegisterDriver(driverJohn);

        var passengerAlice = new Passenger("Alice", dispatch);
        passengerAlice.RequestRide("Central Park");

        Console.ReadKey();
    }
}