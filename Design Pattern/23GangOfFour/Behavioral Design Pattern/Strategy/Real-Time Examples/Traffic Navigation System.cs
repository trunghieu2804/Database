using System;
namespace StrategyDesignPattern5;

/// <summary>
/// A Traffic Navigation System needs to find the best route based on different strategies: the fastest, shortest, or most scenic routes.
/// </summary>

//Strategy (Interface)
public interface IRouteStrategy
{
    string FindRoute(string start, string end);
}

//Concrete Strategies
public class FastestRoute : IRouteStrategy
{
    public string FindRoute(string start, string end)
    {
        // Logic to find the fastest route based on current traffic, highways, etc.
        return $"Fastest route from {start} to {end} via Highway A1.";
    }
}

public class ShortestRoute : IRouteStrategy
{
    public string FindRoute(string start, string end)
    {
        // Logic to find the shortest distance route, might not always be the fastest.
        return $"Shortest route from {start} to {end} via Local Road L45.";
    }
}

public class ScenicRoute : IRouteStrategy
{
    public string FindRoute(string start, string end)
    {
        // Logic to find the most scenic route, might be longer in terms of distance and time.
        return $"Scenic route from {start} to {end} via Coastline Road C23.";
    }
}

//Context
public class NavigationSystem
{
    private IRouteStrategy _routeStrategy;

    public NavigationSystem(IRouteStrategy routeStrategy)
    {
        _routeStrategy = routeStrategy;
    }

    public string Navigate(string start, string end)
    {
        return _routeStrategy.FindRoute(start, end);
    }
}

// Testing the Strategy Design Pattern
// Client Code
public class Client
{
    public static void Main1()
    {
        string startingPoint = "Point A";
        string destination = "Point B";

        // Navigate using the Fastest Route
        NavigationSystem navSystem = new NavigationSystem(new FastestRoute());
        Console.WriteLine(navSystem.Navigate(startingPoint, destination));

        // Navigate using the Shortest Route
        navSystem = new NavigationSystem(new ShortestRoute());
        Console.WriteLine(navSystem.Navigate(startingPoint, destination));

        // Navigate using the Scenic Route
        navSystem = new NavigationSystem(new ScenicRoute());
        Console.WriteLine(navSystem.Navigate(startingPoint, destination));

        Console.ReadKey();
    }
}