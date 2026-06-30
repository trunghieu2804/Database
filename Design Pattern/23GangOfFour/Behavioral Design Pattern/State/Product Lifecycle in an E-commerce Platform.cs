using System;
namespace StateDesignPattern7;

/// <summary>
/// Think of a product on an online marketplace. It can have states like “Draft”, “Live”, “Out of Stock”, and “Archived”.
/// 
/// - State Interface: Describes actions such as “Publish”, “Restock”, “SellOut”, and “Archive”.
/// - Concrete State Classes: Implement the State interface for each product state.
/// - Context: Represents the product.

/// </summary>

// State Interface
public interface IProductState
{
    void Publish();
    void Restock();
    void SellOut();
    void Archive();
}

// Concrete State Classes
public class Draft : IProductState
{
    public void Publish() => Console.WriteLine("Product is now live.");
    public void Restock() => Console.WriteLine("Draft products can't be restocked.");
    public void SellOut() => Console.WriteLine("Draft products can't be sold out.");
    public void Archive() => Console.WriteLine("Draft product archived.");
}

public class Live : IProductState
{
    public void Publish() => Console.WriteLine("Product is already live.");
    public void Restock() => Console.WriteLine("Product restocked.");
    public void SellOut() => Console.WriteLine("Product is now out of stock.");
    public void Archive() => Console.WriteLine("Live product archived.");
}

public class OutOfStock : IProductState
{
    public void Publish() => Console.WriteLine("Out of stock product can't be published.");
    public void Restock() => Console.WriteLine("Product is back in stock and live.");
    public void SellOut() => Console.WriteLine("Product is already out of stock.");
    public void Archive() => Console.WriteLine("Out of stock product archived.");
}

public class Archived : IProductState
{
    public void Publish() => Console.WriteLine("Archived product can't be published.");
    public void Restock() => Console.WriteLine("Archived products can't be restocked.");
    public void SellOut() => Console.WriteLine("Archived products can't be sold out.");
    public void Archive() => Console.WriteLine("Product is already archived.");
}

// Context
public class Product
{
    private IProductState _currentState = new Draft();

    public void SetState(IProductState state) => _currentState = state;

    public void Publish() => _currentState.Publish();
    public void Restock() => _currentState.Restock();
    public void SellOut() => _currentState.SellOut();
    public void Archive() => _currentState.Archive();
}

// Testing the State Pattern
public class Program
{
    public static void Main1()
    {
        Product product = new Product();

        product.Publish();
        product.SellOut();

        product.SetState(new OutOfStock());
        product.Restock();
        product.SellOut();
        product.Archive(); 
        
        Console.ReadKey();
    }
}