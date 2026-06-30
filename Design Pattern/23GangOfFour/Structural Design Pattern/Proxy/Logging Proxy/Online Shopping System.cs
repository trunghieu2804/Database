using System;
namespace LoggingProxyDesignPattern3;

/// <summary>
/// In an online shopping system, there’s an operation to place an order. 
/// We want to log each order placement for tracking and auditing purposes.
/// 
/// In this real-time example from an online shopping system, when an order is placed using the proxy, it logs both the attempt to place the order and the successful placement. 
/// The core order service (OrderService) is solely responsible for placing the order and remains unaffected by logging concerns.
/// </summary>


//Subject Interface(Order Operations):
//This interface will define the operation to place an order.
public interface IOrderService
{
    void PlaceOrder(string product, int quantity);
}

//Real Subject(Actual Order Service):
//This class will implement the IOrderService interface and execute the actual order placement.
public class OrderService : IOrderService
{
    public void PlaceOrder(string product, int quantity)
    {
        // Logic to place an order.
        Console.WriteLine($"Order placed! Product: {product}, Quantity: {quantity}");
    }
}

//Logging Proxy:
//This is our proxy that will intercept calls to PlaceOrder and log them.
public class LoggingOrderServiceProxy : IOrderService
{
    private readonly IOrderService _orderService;
    private readonly ILogger _logger;

    public LoggingOrderServiceProxy(IOrderService orderService, ILogger logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    public void PlaceOrder(string product, int quantity)
    {
        _logger.Log($"Attempting to place order. Product: {product}, Quantity: {quantity}");
        _orderService.PlaceOrder(product, quantity);
        _logger.Log($"Order successfully placed. Product: {product}, Quantity: {quantity}");
    }
}

//Logger Interface & Console Logger Implementation:
public interface ILogger
{
    void Log(string message);
}

public class ConsoleLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine($"[LOG]: {message}");
    }
}

//Client Code
//Testing Logging Proxy Design Pattern
public class Program
{
    public static void Main1()
    {
        IOrderService orderService = new OrderService();
        ILogger logger = new ConsoleLogger();
        IOrderService proxyOrderService = new LoggingOrderServiceProxy(orderService, logger);

        proxyOrderService.PlaceOrder("Laptop", 1);
        Console.ReadKey();
    }
}