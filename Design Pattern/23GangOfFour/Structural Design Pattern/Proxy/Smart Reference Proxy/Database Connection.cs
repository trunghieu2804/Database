using System;
using System.Collections.Generic;
using System.Linq;
namespace SmartReferenceProxyDesignPattern2;

/// <summary>
/// In modern applications, database connections are expensive to create and destroy frequently. 
/// Hence, a connection pool is maintained where connections are reused. 
/// When an application needs a database connection, it requests one from the pool rather than creating a new one. 
/// Once the application is done with the connection, it returns it to the pool, allowing another part of the application (or another application altogether) to be reused.
/// </summary>

//IDatabaseConnection (Subject)
public interface IDatabaseConnection
{
    void ExecuteQuery(string query);
}

//DatabaseConnection (RealSubject)
public class DatabaseConnection : IDatabaseConnection
{
    public void ExecuteQuery(string query)
    {
        Console.WriteLine($"Executing query: {query}");
    }
}

//DatabaseConnectionProxy (Proxy)
public class DatabaseConnectionProxy : IDatabaseConnection
{
    private DatabaseConnection _connection;
    private static List<DatabaseConnection> _availableConnections = new List<DatabaseConnection>
    {
        new DatabaseConnection(), new DatabaseConnection(), new DatabaseConnection()
    };

    public DatabaseConnectionProxy()
    {
        _connection = GetConnectionFromPool();
    }

    public void ExecuteQuery(string query)
    {
        Console.WriteLine("Proxy: Checking connection health...");
        // Assume there's a method to check connection health, omitted for brevity.
        if (ConnectionIsHealthy())
        {
            _connection.ExecuteQuery(query);
            ReturnConnectionToPool(_connection);
        }
        else
        {
            Console.WriteLine("Proxy: Connection is unhealthy. Trying another one...");
            _connection = GetConnectionFromPool();
            _connection.ExecuteQuery(query);
            ReturnConnectionToPool(_connection);
        }
    }

    private DatabaseConnection GetConnectionFromPool()
    {
        // For simplicity, just get the first available connection.
        var connection = _availableConnections.FirstOrDefault();
        _availableConnections.Remove(connection);
        return connection;
    }

    private void ReturnConnectionToPool(DatabaseConnection connection)
    {
        _availableConnections.Add(connection);
    }

    private bool ConnectionIsHealthy()
    {
        // Logic to check connection health, omitted for brevity.
        return true;
    }
}

//Client Code
//Testing Smart Reference Proxy Design Pattern
public class Program
{
    public static void Main1()
    {
        IDatabaseConnection connection = new DatabaseConnectionProxy();
        connection.ExecuteQuery("SELECT * FROM users");
        Console.ReadKey();
    }
}