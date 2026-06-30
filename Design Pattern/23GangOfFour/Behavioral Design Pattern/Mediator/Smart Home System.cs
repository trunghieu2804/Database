using System;
namespace MediatorDesignPattern3;

/// <summary>
/// Consider a smart home system where different components like lights, windows, curtains, and heaters can interact with each other through a central hub or controller.
/// </summary>

// Mediator
public interface IHomeController
{
    void Notify(Component sender, string eventInfo);
}

public class HomeController : IHomeController
{
    public void Notify(Component sender, string eventInfo)
    {
        if (sender is Window && eventInfo == "opened")
        {
            Console.WriteLine("Turning off heater...");
            Console.WriteLine("Turning off lights...");
        }
        // Add more interactions as needed...
    }
}

// Abstract Colleague
public abstract class Component
{
    protected IHomeController _controller;

    public Component(IHomeController controller)
    {
        _controller = controller;
    }
}

// Concrete Colleagues
public class Window : Component
{
    public Window(IHomeController controller) : base(controller) { }

    public void Open()
    {
        Console.WriteLine("Window opened.");
        _controller.Notify(this, "opened");
    }
}

public class Heater : Component
{
    public Heater(IHomeController controller) : base(controller) { }

    public void TurnOn()
    {
        Console.WriteLine("Heater turned on.");
    }
}

// Testing the Mediator Design Pattern
// Client Code
public class Client
{
    public static void Main1()
    {
        // Usage
        var homeController = new HomeController();
        var window = new Window(homeController);
        var heater = new Heater(homeController);

        window.Open();  // This should notify the controller to turn off heater and lights

        Console.ReadKey();
    }
}