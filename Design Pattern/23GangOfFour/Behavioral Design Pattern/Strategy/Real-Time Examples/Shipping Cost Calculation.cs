using System;
namespace StrategyDesignPattern4;

/// <summary>
/// Let’s consider Shipping Cost Calculation for an e-commerce system. 
/// Various shipping methods (like Express, Standard, or Economy) might be available, and each will have its own strategy for calculating the cost based on factors like weight, destination, and delivery speed.
/// </summary>

//Strategy (Interface)
public interface IShippingStrategy
{
    double CalculateCost(double weight, string destination);
}

//Concrete Strategies
public class ExpressShipping : IShippingStrategy
{
    public double CalculateCost(double weight, string destination)
    {
        // Express shipping has a base cost and increases with weight
        return 10 + (2 * weight);
    }
}

public class StandardShipping : IShippingStrategy
{
    public double CalculateCost(double weight, string destination)
    {
        // Standard shipping has a fixed cost regardless of weight
        return 5;
    }
}

public class EconomyShipping : IShippingStrategy
{
    public double CalculateCost(double weight, string destination)
    {
        // Economy shipping costs decrease as weight increases
        return 15 - (0.1 * weight);
    }
}

//Context
public class Order
{
    private IShippingStrategy _shippingStrategy;
    private double _weight;
    private string _destination;

    public Order(IShippingStrategy shippingStrategy, double weight, string destination)
    {
        _shippingStrategy = shippingStrategy;
        _weight = weight;
        _destination = destination;
    }

    public double GetTotalShippingCost()
    {
        return _shippingStrategy.CalculateCost(_weight, _destination);
    }
}

// Testing the Strategy Design Pattern
// Client Code
public class Client
{
    public static void Main1()
    {
        double weight = 10.00; // Assume 10kg package weight
        string destination = "New York"; // Destination city (could be used in more complex strategies)

        // Express Shipping Calculation
        Order expressOrder = new Order(new ExpressShipping(), weight, destination);
        Console.WriteLine($"Total Shipping Cost (Express): {expressOrder.GetTotalShippingCost()}");

        // Standard Shipping Calculation
        Order standardOrder = new Order(new StandardShipping(), weight, destination);
        Console.WriteLine($"Total Shipping Cost (Standard): {standardOrder.GetTotalShippingCost()}");

        // Economy Shipping Calculation
        Order economyOrder = new Order(new EconomyShipping(), weight, destination);
        Console.WriteLine($"Total Shipping Cost (Economy): {economyOrder.GetTotalShippingCost()}");

        Console.ReadKey();
    }
}