using System;
namespace LoggingProxyDesignPattern;

// Subject interface
public interface ISubject
{
    void PerformOperation();
}

// RealSubject class
public class RealSubject : ISubject
{
    public void PerformOperation()
    {
        Console.WriteLine("Operation performed by RealSubject");
    }
}

// Proxy class
public class LoggingProxy : ISubject
{
    private readonly ISubject _realSubject;
    private readonly ILogger _logger;

    public LoggingProxy(ISubject realSubject, ILogger logger)
    {
        _realSubject = realSubject ?? throw new ArgumentNullException(nameof(realSubject));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void PerformOperation()
    {
        _logger.Log("PerformOperation method called on RealSubject");
        _realSubject.PerformOperation();
    }
}

// Logger interface
public interface ILogger
{
    void Log(string message);
}

// Console logger implementation
public class ConsoleLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine($"LOG: {message}");
    }
}

//Client Code
//Testing Logging Proxy Design Pattern
public class Program
{
    public static void Main1()
    {
        ISubject subject = new RealSubject();
        ILogger logger = new ConsoleLogger();
        ISubject proxy = new LoggingProxy(subject, logger);

        // Client interacts with the proxy instead of the real subject
        proxy.PerformOperation();
        Console.ReadKey();
    }
}