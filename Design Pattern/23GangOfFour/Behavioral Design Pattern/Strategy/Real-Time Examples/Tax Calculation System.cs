using System;
namespace StrategyDesignPattern3;

/// <summary>
/// Consider a Tax Calculation System for an e-commerce platform that sells products internationally. 
/// Countries might have different tax calculation strategies based on their rules and regulations.
/// </summary>

//Strategy (Interface)
public interface ITaxStrategy
{
    double CalculateTax(double purchaseAmount);
}

//Concrete Strategies
public class USTaxStrategy : ITaxStrategy
{
    public double CalculateTax(double purchaseAmount)
    {
        // Example: US has a flat 8% tax rate (this is a simplification)
        return 0.08 * purchaseAmount;
    }
}

public class UKTaxStrategy : ITaxStrategy
{
    public double CalculateTax(double purchaseAmount)
    {
        // Example: UK has a 20% VAT (again, this is a simplification)
        return 0.20 * purchaseAmount;
    }
}

public class IndiaTaxStrategy : ITaxStrategy
{
    public double CalculateTax(double purchaseAmount)
    {
        // Example: India has 18% GST for certain goods (simplification)
        return 0.18 * purchaseAmount;
    }
}

//Context
public class ShoppingCart
{
    private ITaxStrategy _taxStrategy;
    private double _purchaseAmount;

    public ShoppingCart(ITaxStrategy taxStrategy, double purchaseAmount)
    {
        _taxStrategy = taxStrategy;
        _purchaseAmount = purchaseAmount;
    }

    public double Checkout()
    {
        double tax = _taxStrategy.CalculateTax(_purchaseAmount);
        return _purchaseAmount + tax;
    }
}

// Testing the Strategy Design Pattern
// Client Code
public class Client
{
    public static void Main1()
    {
        double purchaseAmount = 100.00;

        // US Tax Calculation
        ShoppingCart cartUS = new ShoppingCart(new USTaxStrategy(), purchaseAmount);
        Console.WriteLine($"Total Amount (with US tax): {cartUS.Checkout()}");

        // UK Tax Calculation
        ShoppingCart cartUK = new ShoppingCart(new UKTaxStrategy(), purchaseAmount);
        Console.WriteLine($"Total Amount (with UK tax): {cartUK.Checkout()}");

        // India Tax Calculation
        ShoppingCart cartIndia = new ShoppingCart(new IndiaTaxStrategy(), purchaseAmount);
        Console.WriteLine($"Total Amount (with India tax): {cartIndia.Checkout()}");

        Console.ReadKey();
    }
}