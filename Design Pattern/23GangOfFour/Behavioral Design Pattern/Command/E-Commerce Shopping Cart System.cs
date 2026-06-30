using System;
namespace CommandDesignPattern8;

/// <summary>
/// In an e-commerce shopping cart, users can add, remove, or update the quantity of products. 
/// Each of these operations can be encapsulated as a command.
/// </summary>

//Command Interface
public interface ICartCommand
{
    void Execute();
    void Undo();
}

//Receiver - ShoppingCart
public class ShoppingCart
{
    public void AddProduct(string productName)
    {
        Console.WriteLine($"Added {productName} to the cart.");
    }

    public void RemoveProduct(string productName)
    {
        Console.WriteLine($"Removed {productName} from the cart.");
    }

    public void UpdateQuantity(string productName, int quantity)
    {
        Console.WriteLine($"Updated {productName}'s quantity to {quantity}.");
    }
}

//Concrete Commands
public class AddProductCommand : ICartCommand
{
    private ShoppingCart _cart;
    private string _productName;

    public AddProductCommand(ShoppingCart cart, string productName)
    {
        _cart = cart;
        _productName = productName;
    }

    public void Execute()
    {
        _cart.AddProduct(_productName);
    }

    public void Undo()
    {
        _cart.RemoveProduct(_productName);
    }
}

public class RemoveProductCommand : ICartCommand
{
    private ShoppingCart _cart;
    private string _productName;

    public RemoveProductCommand(ShoppingCart cart, string productName)
    {
        _cart = cart;
        _productName = productName;
    }

    public void Execute()
    {
        _cart.RemoveProduct(_productName);
    }

    public void Undo()
    {
        _cart.AddProduct(_productName);
    }
}

public class UpdateQuantityCommand : ICartCommand
{
    private ShoppingCart _cart;
    private string _productName;
    private int _quantity;
    private int _previousQuantity;

    public UpdateQuantityCommand(ShoppingCart cart, string productName, int quantity, int previousQuantity)
    {
        _cart = cart;
        _productName = productName;
        _quantity = quantity;
        _previousQuantity = previousQuantity;
    }

    public void Execute()
    {
        _cart.UpdateQuantity(_productName, _quantity);
    }

    public void Undo()
    {
        _cart.UpdateQuantity(_productName, _previousQuantity);
    }
}

//Invoker - UserInterface
public class UserInterface
{
    private ICartCommand _command;

    public void SetCommand(ICartCommand command)
    {
        _command = command;
    }

    public void ExecuteAction()
    {
        _command.Execute();
    }

    public void UndoAction()
    {
        _command.Undo();
    }
}

// Testing the Command Design Pattern
// Client Code
public class Program
{
    public static void Main1()
    {
        // Receiver
        ShoppingCart cart = new ShoppingCart();

        // Invoker
        UserInterface ui = new UserInterface();

        // User adds a product
        ui.SetCommand(new AddProductCommand(cart, "Laptop"));
        ui.ExecuteAction();

        // User removes a product
        ui.SetCommand(new RemoveProductCommand(cart, "Laptop"));
        ui.ExecuteAction();

        // User undoes the remove action
        ui.UndoAction();

        Console.ReadKey();
    }
}