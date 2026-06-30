using System;
using System.Threading;
using System.Threading.Tasks;

namespace SynchronizationProxyDesignPattern2;

/// <summary>
/// A shared printer in an office environment. Multiple employees (represented by threads) want to print their documents on this shared printer. We can use the Synchronization Proxy pattern to prevent clashes and ensure that documents are printed without interruption.

/// </summary>

//Printer(The actual object that does the printing) :
public class Printer
{
    public void PrintDocument(string document)
    {
        Console.WriteLine($"Printing: {document}");
        Thread.Sleep(1000); // Simulate the time taken to print.
        Console.WriteLine($"Finished Printing: {document}");
    }
}

//PrinterProxy(The Synchronization Proxy) :
public class PrinterProxy
{
    private readonly Printer _printer = new Printer();
    private readonly object _lock = new object();

    public void Print(string document)
    {
        lock (_lock)
        {
            _printer.PrintDocument(document);
        }
    }
}

//Client Code
//Testing Synchronization Proxy Design Pattern
public class Program
{
    public static void Main1()
    {
        PrinterProxy proxy = new PrinterProxy();

        // Employees trying to print their documents simultaneously
        Task.Run(() => proxy.Print("Document A"));
        Task.Run(() => proxy.Print("Document B"));
        Task.Run(() => proxy.Print("Document C"));
        Console.ReadKey();
    }
}