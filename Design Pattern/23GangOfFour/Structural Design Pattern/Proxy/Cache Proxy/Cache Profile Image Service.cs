using System;
using System.Collections.Generic;

namespace CacheProxyDesignPattern2;

/// <summary>
/// Suppose you’re developing a social networking application where users can view their friends’ profile pictures. 
/// Every time a user views a friend’s profile, the system fetches the friend’s profile picture. 
/// Retrieving the profile picture from the database or a file system each time is inefficient, especially if it’s a frequent operation.
/// </summary>


public interface IProfilePictureService
{
    byte[] GetProfilePicture(int userId);
}

public class DatabaseProfilePictureService : IProfilePictureService
{
    public byte[] GetProfilePicture(int userId)
    {
        Console.WriteLine($"Fetching profile picture for user {userId} from database...");
        // Simulating database fetch with a byte array.
        // Simplified representation of a user's image.
        byte[] barray = new byte[1000];
        return barray; 
    }
}

public class CachedProfilePictureService : IProfilePictureService
{
    private readonly IProfilePictureService _service;
    private readonly Dictionary<int, byte[]> _cache = new Dictionary<int, byte[]>();

    public CachedProfilePictureService(IProfilePictureService service)
    {
        _service = service;
    }

    public byte[] GetProfilePicture(int userId)
    {
        if (_cache.ContainsKey(userId))
        {
            Console.WriteLine($"Returning cached profile picture for user {userId}.");
            return _cache[userId];
        }

        var picture = _service.GetProfilePicture(userId);
        _cache[userId] = picture;
        return picture;
    }
}

//Client Code
//Testing Cache Proxy Design Pattern
public class Program
{
    public static void Main1()
    {
        IProfilePictureService service = new CachedProfilePictureService(new DatabaseProfilePictureService());

        var pic1 = service.GetProfilePicture(1); // Fetches from database.
        var pic2 = service.GetProfilePicture(1); // Returns from cache.
        var pic3 = service.GetProfilePicture(2); // Fetches from database.
        Console.ReadKey();
    }
}