using System;
namespace StateDesignPattern2;

/// <summary>
/// Mobile phones often have different ringer modes like “Silent”, “Vibration”, and “Ringing”. 
/// Depending on the mode, the behavior of an incoming call will differ.
/// </summary>


// State Interface
public interface IRingerState
{
    void HandleIncomingCall();
}

// Concrete State Classes
public class Silent : IRingerState
{
    public void HandleIncomingCall()
    {
        Console.WriteLine("No Sound. Flash notification light.");
    }
}

public class Vibration : IRingerState
{
    public void HandleIncomingCall()
    {
        Console.WriteLine("Vibrate The Phone.");
    }
}

public class Ringing : IRingerState
{
    public void HandleIncomingCall()
    {
        Console.WriteLine("Play The Ringtone.");
    }
}

// Context
public class MobilePhone
{
    private IRingerState _currentState;

    public MobilePhone()
    {
        // Default state
        _currentState = new Ringing();
    }

    public void SetState(IRingerState state)
    {
        _currentState = state;
    }

    public void IncomingCall()
    {
        _currentState.HandleIncomingCall();
    }
}

// Test the State Pattern
public class Program
{
    public static void Main1(string[] args)
    {
        MobilePhone phone = new MobilePhone();

        phone.IncomingCall(); // Output: Play The Ringtone.

        phone.SetState(new Silent());
        phone.IncomingCall(); // Output: No Sound. Flash notification light.

        phone.SetState(new Vibration());
        phone.IncomingCall(); // Output: Vibrate The Phone.

        Console.ReadKey();
    }
}