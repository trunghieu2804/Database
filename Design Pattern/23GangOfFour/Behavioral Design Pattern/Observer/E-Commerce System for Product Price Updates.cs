using System;
using System.Collections.Generic;

namespace ObserverDesignPattern6;

/// <summary>
/// Consider an e-commerce platform where customers can track price drops on particular products. 
/// When a product’s price changes, all customers who have expressed interest in that product (by adding it to a “watchlist” or “wishlist”) should be notified.
/// </summary>


public class Program
{
    public static void Main1()
    {
        Product SamsungMobile = new Product("Samsung Mobile", 1500.00);

        Customer Pranaya = new Customer("Pranaya");
        Customer Priyanka = new Customer("Priyanka");
        Customer Rout = new Customer("Rout");

        //AddWatcher
        SamsungMobile.AddWatcher(Pranaya);   // Pranaya wants to watch the price of the Samsung Mobile
        SamsungMobile.AddWatcher(Priyanka);  // Priyanka wants to watch the price of the Samsung Mobile
        SamsungMobile.AddWatcher(Rout);      // Rout also wants to watch the price of the Samsung Mobile

        //RemoveWatcher
        SamsungMobile.RemoveWatcher(Priyanka);

        // Simulating a price change
        SamsungMobile.Price = 1000.00;

        Console.ReadKey();
    }
}

// Observer Interface
public interface ICustomer
{
    void Notify(Product product);
}

// Concrete Observer: Customer
public class Customer : ICustomer
{
    public string CustomerName { get; private set; }

    public Customer(string name)
    {
        CustomerName = name;
    }

    public void Notify(Product product)
    {
        Console.WriteLine($"{CustomerName}, the price of {product.ProductName} has changed to ${product.Price}!");
    }
}

// Subject Interface
public interface IProduct
{
    void AddWatcher(ICustomer customer);
    void RemoveWatcher(ICustomer customer);
    void NotifyWatchers();
}

// Concrete Subject: Product
public class Product : IProduct
{
    private List<ICustomer> _customers = new List<ICustomer>();
    public string ProductName { get; private set; }
    private double _price;

    public Product(string name, double price)
    {
        ProductName = name;
        _price = price;
    }

    public double Price
    {
        get { return _price; }
        set
        {
            if (_price != value)
            {
                _price = value;
                NotifyWatchers();
            }
        }
    }

    public void AddWatcher(ICustomer customer)
    {
        _customers.Add(customer);
    }

    public void RemoveWatcher(ICustomer customer)
    {
        _customers.Remove(customer);
    }

    public void NotifyWatchers()
    {
        foreach (var customer in _customers)
        {
            customer.Notify(this);
        }
    }
}