using System;
namespace StateDesignPattern4;

/// <summary>
/// The traffic light typically transitions between three states: “Red”, “Yellow”, and “Green”. 
/// Each state has a specific behavior, and the transition follows a pattern.
/// </summary>

// State Interface
public interface ITrafficLightState
{
    void TransitionToNextState(TrafficLight trafficLight);
    void DisplayState();
}

// Concrete State Classes
public class Red : ITrafficLightState
{
    public void TransitionToNextState(TrafficLight trafficLight)
    {
        trafficLight.SetState(new Green());
    }

    public void DisplayState()
    {
        Console.WriteLine("Traffic Light is RED. Cars should STOP.");
    }
}

public class Green : ITrafficLightState
{
    public void TransitionToNextState(TrafficLight trafficLight)
    {
        trafficLight.SetState(new Yellow());
    }

    public void DisplayState()
    {
        Console.WriteLine("Traffic Light is GREEN. Cars can GO.");
    }
}

public class Yellow : ITrafficLightState
{
    public void TransitionToNextState(TrafficLight trafficLight)
    {
        trafficLight.SetState(new Red());
    }

    public void DisplayState()
    {
        Console.WriteLine("Traffic Light is YELLOW. Cars should get ready to STOP.");
    }
}

// Context
public class TrafficLight
{
    private ITrafficLightState _currentState;

    public TrafficLight()
    {
        // Initial state
        _currentState = new Red();
    }

    public void SetState(ITrafficLightState state)
    {
        _currentState = state;
    }

    public void ChangeState()
    {
        _currentState.TransitionToNextState(this);
    }

    public void DisplayCurrentState()
    {
        _currentState.DisplayState();
    }
}

// Test the State Pattern
public class Program
{
    public static void Main1()
    {
        TrafficLight trafficLight = new TrafficLight();

        trafficLight.DisplayCurrentState(); // Output: Traffic Light is RED. Cars should STOP.

        trafficLight.ChangeState();
        trafficLight.DisplayCurrentState(); // Output: Traffic Light is GREEN. Cars can GO.

        trafficLight.ChangeState();
        trafficLight.DisplayCurrentState(); // Output: Traffic Light is YELLOW. Cars should get ready to STOP.

        trafficLight.ChangeState();
        trafficLight.DisplayCurrentState(); // Output: Traffic Light is RED. Cars should STOP.

        Console.ReadKey();
    }
}