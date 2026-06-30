using System;
namespace CommandDesignPattern3;

/// <summary>
/// In a smart home, a user can use voice commands to control devices such as lights, fans, and thermostats. 
/// Each voice command corresponds to an operation a specific device needs to execute.
/// </summary>

//Command Interface
public interface ICommand
{
    void Execute();
}

//Receivers
//Receiver - Light
public class Light
{
    public void TurnOn()
    {
        Console.WriteLine("Light turned ON");
    }

    public void TurnOff()
    {
        Console.WriteLine("Light turned OFF");
    }
}

//Receiver - Fan
public class Fan
{
    public void Start()
    {
        Console.WriteLine("Fan started");
    }

    public void Stop()
    {
        Console.WriteLine("Fan stopped");
    }
}

//Concrete Commands
public class LightOnCommand : ICommand
{
    private Light _light;

    public LightOnCommand(Light light)
    {
        _light = light;
    }

    public void Execute()
    {
        _light.TurnOn();
    }
}

public class LightOffCommand : ICommand
{
    private Light _light;

    public LightOffCommand(Light light)
    {
        _light = light;
    }

    public void Execute()
    {
        _light.TurnOff();
    }
}

public class FanStartCommand : ICommand
{
    private Fan _fan;

    public FanStartCommand(Fan fan)
    {
        _fan = fan;
    }

    public void Execute()
    {
        _fan.Start();
    }
}

public class FanStopCommand : ICommand
{
    private Fan _fan;

    public FanStopCommand(Fan fan)
    {
        _fan = fan;
    }

    public void Execute()
    {
        _fan.Stop();
    }
}

//Invoker - Voice Assistant
public class VoiceAssistant
{
    private ICommand _command;

    public void SetCommand(ICommand command)
    {
        _command = command;
    }

    public void HearVoiceCommand()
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
        Light livingRoomLight = new Light();
        Fan bedroomFan = new Fan();

        ICommand turnLightOn = new LightOnCommand(livingRoomLight);
        ICommand turnLightOff = new LightOffCommand(livingRoomLight);
        ICommand startFan = new FanStartCommand(bedroomFan);
        ICommand stopFan = new FanStopCommand(bedroomFan);

        VoiceAssistant assistant = new VoiceAssistant();

        // User gives a voice command to turn on the light
        assistant.SetCommand(turnLightOn);
        assistant.HearVoiceCommand();

        // User gives a voice command to start the fan
        assistant.SetCommand(startFan);
        assistant.HearVoiceCommand();

        // User gives a voice command to turn off the light
        assistant.SetCommand(turnLightOff);
        assistant.HearVoiceCommand();

        Console.ReadKey();
    }
}