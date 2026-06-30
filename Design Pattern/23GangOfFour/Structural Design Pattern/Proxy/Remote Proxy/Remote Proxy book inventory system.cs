using System;
using System.Net.Http;

namespace RemoteProxyDesignPattern3;

/// <summary>
/// Imagine a scenario where a bookstore wants to check the availability of a specific book, but the inventory system is hosted remotely.
/// 
/// This pattern is quite common in systems integration scenarios. 
/// For instance, when your local system needs to fetch data from a remote system, SDKs provided by services (like AWS SDK, Azure SDK, etc.) often employ this pattern internally. 
/// They give your local classes (proxies) to interact with, which, under the hood, manage all the complexities of network communication, serialization, error handling, and more.
/// </summary>


//Subject Interface:
//This is the common interface that both the real subject and the proxy will implement.
public interface IBookInventory
{
    int GetAvailableCopies(string isbn);
}

//Real Subject (remote system):
//Although you typically wouldn't have direct access to the real subject in a remote proxy setup, 
//for the sake of understanding, let's visualize the real system:
// This represents the actual remote inventory system
public class RemoteBookInventory : IBookInventory
{
    public int GetAvailableCopies(string isbn)
    {
        // Logic to retrieve book information from a remote database
        // For simplicity, let's assume a hardcoded value.
        return 10;
    }
}

//Remote Proxy:
//This is the local representative for the remote service.
public class BookInventoryProxy : IBookInventory
{
    private readonly HttpClient _httpClient;
    private const string serviceUrl = "https://remotebookinventory.com/api";

    public BookInventoryProxy()
    {
        _httpClient = new HttpClient();
    }

    public int GetAvailableCopies(string isbn)
    {
        var response = _httpClient.GetStringAsync($"{serviceUrl}/availableCopies?isbn={isbn}").Result;
        return int.Parse(response);
    }
}

//Client Code
//This is the bookstore trying to fetch the availability of a book.
// Testing Remote Proxy Design Pattern
public class Program
{
    public static void Main1()
    {
        IBookInventory inventory = new BookInventoryProxy();
        int copies = inventory.GetAvailableCopies("978-1234567890");
        Console.WriteLine($"Available copies: {copies}");
        Console.ReadKey();
    }
}