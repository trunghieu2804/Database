using System;
namespace MediatorDesignPattern4;

/// <summary>
/// Imagine a UI framework where components can notify other components of state changes. 
/// For instance, selecting an option in a dropdown might display or hide other related controls.
/// </summary>

// Mediator
public interface IUIController
{
    void Notify(UIComponent sender, string eventInfo);
}

public class UIController : IUIController
{
    public void Notify(UIComponent sender, string eventInfo)
    {
        if (sender is Dropdown && eventInfo == "option1_selected")
        {
            Console.WriteLine("Displaying additional text fields...");
        }
        // More interactions as needed...
    }
}

// Abstract Colleague
public abstract class UIComponent
{
    protected IUIController _controller;

    public UIComponent(IUIController controller)
    {
        _controller = controller;
    }
}

// Concrete Colleagues
public class Dropdown : UIComponent
{
    public Dropdown(IUIController controller) : base(controller) { }

    public void SelectOption(string option)
    {
        Console.WriteLine($"Option {option} selected.");
        _controller.Notify(this, $"{option}_selected");
    }
}

public class TextField : UIComponent
{
    public TextField(IUIController controller) : base(controller) { }

    public void Display()
    {
        Console.WriteLine("Text field displayed.");
    }
}

// Testing the Mediator Design Pattern
// Client Code
public class Client
{
    public static void Main1()
    {
        // Usage
        var uiController = new UIController();
        var dropdown = new Dropdown(uiController);
        var textField = new TextField(uiController);

        dropdown.SelectOption("option1");  // This should notify the UI controller to display additional text fields

        Console.ReadKey();
    }
}