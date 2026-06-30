using System;
using System.Collections.Generic;

namespace CacheProxyDesignPattern;

// The Service Interface
public interface IService
{
    string GetData(int key);
}

// The Actual Service (could be some slow or expensive operations)
public class ActualService : IService
{
    public string GetData(int key)
    {
        Console.WriteLine("Fetching data for key: " + key);
        return "Data for " + key;
    }
}

// The Cache Proxy Service
public class CacheProxyService : IService
{
    private readonly IService _service;
    private readonly Dictionary<int, string> _cache = new Dictionary<int, string>();

    public CacheProxyService(IService service)
    {
        _service = service;
    }

    public string GetData(int key)
    {
        if (_cache.ContainsKey(key))
        {
            Console.WriteLine("Returning cached data for key: " + key);
            return _cache[key];
        }

        string result = _service.GetData(key);
        _cache[key] = result;
        return result;
    }
}

//Client Code
//Testing Cache Proxy Design Pattern
public class Program
{
    public static void Main1()
    {
        IService service = new CacheProxyService(new ActualService());

        Console.WriteLine(service.GetData(1)); // Fetching data for key: 1
        Console.WriteLine(service.GetData(1)); // Returning cached data for key: 1
        Console.WriteLine(service.GetData(2)); // Fetching data for key: 2
        Console.ReadKey();
    }
}