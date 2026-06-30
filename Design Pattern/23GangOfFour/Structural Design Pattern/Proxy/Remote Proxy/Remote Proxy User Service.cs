using System;
namespace RemoteProxyDesignPattern;

/// <summary>
/// The key idea behind the Remote Proxy pattern is to provide a local object that abstracts and manages the complexities of remote communication, making it appear as though the actual object is local.
/// </summary>


// 1. Subject Interface
public interface IUserService
{
    string GetUserName(int userId);
}

// 2. Real Subject
public class RealUserService : IUserService
{
    public string GetUserName(int userId)
    {
        // In a real-world scenario, this might pull data from a database.
        return $"User_{userId}";
    }
}

// 3. Remote Proxy
public class RemoteUserServiceProxy : IUserService
{
    public string GetUserName(int userId)
    {
        // Simulate a remote call to the real service
        return RemoteMethodCall(userId);
    }

    private string RemoteMethodCall(int userId)
    {
        // In a real-world scenario, this would involve networking code
        // that communicates with the remote service.
        // For simplicity, we'll simulate a remote call here.

        RealUserService remoteService = new RealUserService();
        return remoteService.GetUserName(userId);
    }
}

// 4. Client Code
// Testing Remote Proxy Design Pattern
public class Program
{
    public static void Main1()
    {
        IUserService userService = new RemoteUserServiceProxy();
        string userName = userService.GetUserName(1);
        Console.WriteLine($"Received username: {userName}");
        Console.ReadKey();
    }
}