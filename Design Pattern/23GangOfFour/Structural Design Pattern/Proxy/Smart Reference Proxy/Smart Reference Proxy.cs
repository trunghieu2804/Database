using System;
namespace SmartReferenceProxyDesignPattern;

//Subject(IService.cs)
public interface IService
{
    void PerformOperation();
}

//RealSubject(Service.cs)
public class Service : IService
{
    public void PerformOperation()
    {
        Console.WriteLine("Service is performing an operation.");
    }
}

//Proxy(ServiceProxy.cs)
public class ServiceProxy : IService
{
    private Service _service;
    private int _referenceCount;

    public ServiceProxy()
    {
        _service = new Service();
        _referenceCount = 0;
    }

    public void PerformOperation()
    {
        LogAccess();
        IncreaseReferenceCount();

        _service.PerformOperation();

        DecreaseReferenceCount();
    }

    private void LogAccess()
    {
        Console.WriteLine("ServiceProxy: Accessing service...");
    }

    private void IncreaseReferenceCount()
    {
        _referenceCount++;
        Console.WriteLine($"ServiceProxy: Increasing reference count to {_referenceCount}.");
    }

    private void DecreaseReferenceCount()
    {
        _referenceCount--;
        Console.WriteLine($"ServiceProxy: Decreasing reference count to {_referenceCount}.");
    }
}
//Client
public class Client
{
    public void ClientCode(IService service)
    {
        service.PerformOperation();
    }
}

//Client Code
//Testing Smart Reference Proxy Design Pattern
public class Program
{
    public static void Main1()
    {
        IService serviceProxy = new ServiceProxy();
        Client client = new Client();

        client.ClientCode(serviceProxy);
        Console.ReadKey();
    }
}