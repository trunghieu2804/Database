using System;
using System.Collections.Generic;

namespace ObserverDesignPattern2;

/// <summary>
/// we have a system that monitors the health of servers. 
/// Whenever a server’s status changes (e.g., from ‘Active’ to ‘Down’), the monitoring system should notify the IT team or any registered observer.
/// </summary>


public class Program
{
    public static void Main1()
    {
        var server = new Server("Server1001", "Active");

        var itTeam = new ITTeam();
        var adminTeam = new AdminTeam();

        server.Attach(itTeam);
        server.Attach(adminTeam);

        Console.WriteLine($"Initial Status: {server.Status}");

        // Simulating a status change
        server.Status = "Down";
        Console.ReadKey();
    }
}

// Observer Interface
public interface IObserver
{
    void Update(string serverName, string status);
}

// Concrete Observer: IT Team
public class ITTeam : IObserver
{
    public void Update(string serverName, string status)
    {
        Console.WriteLine($"IT Team Alert: Server {serverName} is now {status}");
    }
}

// Concrete Observer: Admin Team
public class AdminTeam : IObserver
{
    public void Update(string serverName, string status)
    {
        Console.WriteLine($"Admin Team Alert: Please note that server {serverName} is now {status}");
    }
}

// Subject Interface
public interface IServerStatusMonitor
{
    void Attach(IObserver observer);
    void Detach(IObserver observer);
    void Notify();
}

// Concrete Subject
public class Server : IServerStatusMonitor
{
    private List<IObserver> _observers = new List<IObserver>();
    public string ServerName { get; set; }
    private string _status;

    public Server(string serverName, string status)
    {
        ServerName = serverName;
        _status = status;
    }

    public string Status
    {
        get { return _status; }
        set
        {
            if (_status != value)
            {
                _status = value;
                Notify();
            }
        }
    }

    public void Attach(IObserver observer)
    {
        _observers.Add(observer);
    }

    public void Detach(IObserver observer)
    {
        _observers.Remove(observer);
    }

    public void Notify()
    {
        foreach (var observer in _observers)
        {
            observer.Update(ServerName, _status);
        }
    }
}