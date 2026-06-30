using System;
using System.Threading.Tasks;

namespace SynchronizationProxyDesignPattern;

/// <summary>
/// This pattern often appears when an object’s methods must be called in a specific sequence or with concurrency constraints.


/// </summary>

//Imagine we have a class Data which needs to be accessed by multiple threads
public class Data
{
    public void SomeOperation()
    {
        Console.WriteLine("Data operation performed.");
    }
}

//Now, let's create a Synchronization Proxy for this class
public class DataProxy
{
    private readonly Data _data = new Data();
    private readonly object _lock = new object();

    public void SafeOperation()
    {
        lock (_lock)
        {
            _data.SomeOperation();
        }
    }
}

//In the code above, the DataProxy class acts as a proxy for the Data class. 
//We've introduced a lock mechanism in the SafeOperation method to ensure that 
//the method from the Data class is thread-safe.

//Client Code
//Testing Synchronization Proxy Design Pattern
public class Program
{
    public static void Main1()
    {
        //Here's how you might use the proxy
        DataProxy proxy = new DataProxy();

        Task.Run(() => proxy.SafeOperation());
        Task.Run(() => proxy.SafeOperation());
        Console.ReadKey();
    }
}