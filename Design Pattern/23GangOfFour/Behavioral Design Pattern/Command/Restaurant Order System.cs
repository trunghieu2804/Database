using System;
using System.Collections.Generic;

namespace CommandDesignPattern2;

/// <summary>
/// In a restaurant, a waiter takes orders from customers. 
/// Each order can be seen as a command. 
/// The kitchen (or chef) is the receiver that will execute these commands. 
/// The waiter doesn’t need to know how a dish is prepared; they must pass the order (command) to the kitchen.
/// </summary>

//Command Interface
public interface IOrderCommand
{
    void Execute();
}

//Receiver - Kitchen
public class Kitchen
{
    public void PreparePasta()
    {
        Console.WriteLine("Preparing Pasta...");
    }

    public void PrepareBurger()
    {
        Console.WriteLine("Preparing Burger...");
    }
}

//Concrete Commands
public class PastaOrderCommand : IOrderCommand
{
    private Kitchen _kitchen;

    public PastaOrderCommand(Kitchen kitchen)
    {
        _kitchen = kitchen;
    }

    public void Execute()
    {
        _kitchen.PreparePasta();
    }
}

public class BurgerOrderCommand : IOrderCommand
{
    private Kitchen _kitchen;

    public BurgerOrderCommand(Kitchen kitchen)
    {
        _kitchen = kitchen;
    }

    public void Execute()
    {
        _kitchen.PrepareBurger();
    }
}

//Invoker - Waiter
public class Waiter
{
    private List<IOrderCommand> _orders = new List<IOrderCommand>();

    public void TakeOrder(IOrderCommand orderCommand)
    {
        _orders.Add(orderCommand);
    }

    public void PlaceOrders()
    {
        foreach (var order in _orders)
        {
            order.Execute();
        }
        _orders.Clear();
    }
}

// Testing the Command Design Pattern
// Client Code
public class Program
{
    public static void Main1()
    {
        Kitchen kitchen = new Kitchen();

        IOrderCommand pastaOrder = new PastaOrderCommand(kitchen);
        IOrderCommand burgerOrder = new BurgerOrderCommand(kitchen);

        Waiter waiter = new Waiter();

        waiter.TakeOrder(pastaOrder);
        waiter.TakeOrder(burgerOrder);

        // Later, the waiter sends all orders to the kitchen
        waiter.PlaceOrders();

        Console.ReadKey();
    }
}