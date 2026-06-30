using System;
namespace CommandDesignPattern1;

/// <summary>
/// Suppose you have a remote control with buttons for turning the TV on, turning it off, increasing the volume, and decreasing the volume. 
/// Each button press is a command the TV (the receiver) must execute.
/// </summary>

//Command Interface
public interface ICommand
{
    void Execute();
}

//Receiver - Television
public class Television
{
    public void TurnOn()
    {
        Console.WriteLine("TV is ON");
    }

    public void TurnOff()
    {
        Console.WriteLine("TV is OFF");
    }

    public void VolumeUp()
    {
        Console.WriteLine("Volume Increased");
    }

    public void VolumeDown()
    {
        Console.WriteLine("Volume Decreased");
    }
}

//Concrete Commands
public class TurnOnCommand : ICommand
{
    private Television _tv;

    public TurnOnCommand(Television tv)
    {
        _tv = tv;
    }

    public void Execute()
    {
        _tv.TurnOn();
    }
}

public class TurnOffCommand : ICommand
{
    private Television _tv;

    public TurnOffCommand(Television tv)
    {
        _tv = tv;
    }

    public void Execute()
    {
        _tv.TurnOff();
    }
}

public class VolumeUpCommand : ICommand
{
    private Television _tv;

    public VolumeUpCommand(Television tv)
    {
        _tv = tv;
    }

    public void Execute()
    {
        _tv.VolumeUp();
    }
}

public class VolumeDownCommand : ICommand
{
    private Television _tv;

    public VolumeDownCommand(Television tv)
    {
        _tv = tv;
    }

    public void Execute()
    {
        _tv.VolumeDown();
    }
}

//Invoker - Remote Control
public class RemoteControl
{
    private ICommand _command;

    public void SetCommand(ICommand command)
    {
        _command = command;
    }

    public void PressButton()
    {
        _command.Execute();
    }
}

// Testing the Command Design Pattern
// Client Code
public class Program
{
    public static void Main1()
    {
        Television tv = new Television();

        ICommand turnOn = new TurnOnCommand(tv);
        ICommand turnOff = new TurnOffCommand(tv);
        ICommand volumeUp = new VolumeUpCommand(tv);
        ICommand volumeDown = new VolumeDownCommand(tv);

        RemoteControl remote = new RemoteControl();

        remote.SetCommand(turnOn);
        remote.PressButton();

        remote.SetCommand(volumeUp);
        remote.PressButton();
        remote.PressButton();  // Increase volume again

        remote.SetCommand(turnOff);
        remote.PressButton();

        Console.ReadKey();
    }
}