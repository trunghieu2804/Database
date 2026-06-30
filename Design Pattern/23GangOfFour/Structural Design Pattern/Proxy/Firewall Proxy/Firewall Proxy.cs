using System;
using System.Collections.Generic;

namespace FirewallProxyDesignPattern;



// Step 1: Define the Subject interface
public interface ISubject
{
    void Request();
}

// Step 2: RealSubject class
public class RealSubject : ISubject
{
    public void Request()
    {
        Console.WriteLine("RealSubject: Handling Request.");
    }
}

// Step 3: Proxy class
public class FirewallProxy : ISubject
{
    private RealSubject _realSubject;
    private List<string> _bannedSites;

    public FirewallProxy()
    {
        _bannedSites = new List<string> { "badsite.com", "malicious.com" };
    }

    public void Request()
    {
        if (IsRequestValid())
        {
            if (_realSubject == null)
                _realSubject = new RealSubject();

            _realSubject.Request();
        }
        else
        {
            Console.WriteLine("FirewallProxy: Access Denied!");
        }
    }

    private bool IsRequestValid()
    {
        // Just for the sake of this example, let's imagine we are checking a website domain.
        string siteBeingAccessed = "badsite.com"; // Hardcoded for the sake of example. This can be dynamic.

        return !_bannedSites.Contains(siteBeingAccessed);
    }
}

//Client Code
//Testing Firewall Proxy Design Pattern
public class Program
{
    public static void Main1()
    {
        ISubject proxy = new FirewallProxy();
        proxy.Request(); // This will print "FirewallProxy: Access Denied!"
        Console.ReadKey();
    }
}