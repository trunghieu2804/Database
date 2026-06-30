using System;
using System.Collections.Generic;

namespace VisitorDesignPattern1;

/// <summary>
/// Imagine you have various computer parts and want to compute the total price for these parts separately. 
/// You might want to list down the part names. 
/// Instead of adding these methods directly into each part’s class, you can utilize the Visitor pattern.
/// </summary>

// Element Interface
interface IComputerPart
{
    void Accept(IComputerPartVisitor computerPartVisitor);
}

// Concrete Elements
class Keyboard : IComputerPart
{
    public void Accept(IComputerPartVisitor computerPartVisitor)
    {
        computerPartVisitor.Visit(this);
    }
}

class Monitor : IComputerPart
{
    public void Accept(IComputerPartVisitor computerPartVisitor)
    {
        computerPartVisitor.Visit(this);
    }
}

class Mouse : IComputerPart
{
    public void Accept(IComputerPartVisitor computerPartVisitor)
    {
        computerPartVisitor.Visit(this);
    }
}

// Visitor Interface
interface IComputerPartVisitor
{
    void Visit(Mouse mouse);
    void Visit(Keyboard keyboard);
    void Visit(Monitor monitor);
}

// Concrete Visitor to compute the price
class PriceVisitor : IComputerPartVisitor
{
    private double totalPrice = 0;

    public double TotalPrice => totalPrice;

    public void Visit(Mouse mouse)
    {
        totalPrice += 25; // Example price for Mouse
    }

    public void Visit(Keyboard keyboard)
    {
        totalPrice += 50; // Example price for Keyboard
    }

    public void Visit(Monitor monitor)
    {
        totalPrice += 100; // Example price for Monitor
    }
}

// Concrete Visitor to list down part names
class NameVisitor : IComputerPartVisitor
{
    private List<string> names = new List<string>();

    public IEnumerable<string> Names => names;

    public void Visit(Mouse mouse)
    {
        names.Add("Mouse");
    }

    public void Visit(Keyboard keyboard)
    {
        names.Add("Keyboard");
    }

    public void Visit(Monitor monitor)
    {
        names.Add("Monitor");
    }
}

// Testing the Visitor Design Pattern
// Client Code
public class Client
{
    public static void Main1()
    {
        var computerParts = new List<IComputerPart>
        {
            new Mouse(),
            new Keyboard(),
            new Monitor()
        };

        var priceVisitor = new PriceVisitor();
        var nameVisitor = new NameVisitor();

        foreach (var part in computerParts)
        {
            part.Accept(priceVisitor);
            part.Accept(nameVisitor);
        }

        Console.WriteLine($"Total Price: {priceVisitor.TotalPrice}");
        Console.WriteLine($"Part Names: {string.Join(", ", nameVisitor.Names)}");

        Console.ReadKey();
    }
}