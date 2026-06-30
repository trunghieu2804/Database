using System;
namespace TemplateMethodDesignPattern1;

/// <summary>
/// a software tool that synchronizes data between a source and a destination. 
/// The steps for synchronization can be generalized as follows:
///     - Open the Source Connection.
///     - Open Destination Connection.
///     - Read data from a source.
///     - Write data to a destination.
///     - Close source connection.
///     - Close destination connection.
/// 
/// However, how you connect to, read from, or write to a source/destination can vary based on the data medium. 
/// For instance, the source could be a database, an API, a local file, etc.
/// </summary>

//Abstract Class(Template)
public abstract class DataSynchronizer
{
    public void Synchronize()
    {
        OpenSource();
        OpenDestination();
        TransferData();
        CloseSource();
        CloseDestination();
    }

    protected abstract void OpenSource();
    protected abstract void OpenDestination();
    protected abstract void TransferData();
    protected abstract void CloseSource();
    protected abstract void CloseDestination();
}

//Concrete Implementations:
//For Database to File synchronization
public class DatabaseToFileSynchronizer : DataSynchronizer
{
    protected override void OpenSource()
    {
        Console.WriteLine("Opening database connection...");
    }

    protected override void OpenDestination()
    {
        Console.WriteLine("Opening file for writing...");
    }

    protected override void TransferData()
    {
        Console.WriteLine("Reading data from database and writing to file...");
    }

    protected override void CloseSource()
    {
        Console.WriteLine("Closing database connection...");
    }

    protected override void CloseDestination()
    {
        Console.WriteLine("Closing file...");
    }
}

//For API to Database synchronization
public class ApiToDatabaseSynchronizer : DataSynchronizer
{
    protected override void OpenSource()
    {
        Console.WriteLine("Connecting to API...");
    }

    protected override void OpenDestination()
    {
        Console.WriteLine("Opening database connection for writing...");
    }

    protected override void TransferData()
    {
        Console.WriteLine("Fetching data from API and inserting into database...");
    }

    protected override void CloseSource()
    {
        Console.WriteLine("Closing API connection...");
    }

    protected override void CloseDestination()
    {
        Console.WriteLine("Closing database connection...");
    }
}

// Testing the Template Method Design Pattern
// Client Code
public class Program
{
    public static void Main1()
    {
        DataSynchronizer dbToFileSync = new DatabaseToFileSynchronizer();
        dbToFileSync.Synchronize();

        Console.WriteLine();

        DataSynchronizer apiToDbSync = new ApiToDatabaseSynchronizer();
        apiToDbSync.Synchronize();

        Console.ReadKey();
    }
}