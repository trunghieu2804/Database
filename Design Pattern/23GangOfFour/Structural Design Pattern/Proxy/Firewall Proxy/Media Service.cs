using System;
using System.Collections.Generic;

namespace FirewallProxyDesignPattern2;

/// <summary>
/// Imagine a streaming platform where users can stream music and videos. 
/// This platform offers different subscription levels: Free, Premium, and VIP. 
/// Each level grants access to different types of content. Also, some content might be geographically restricted.
/// </summary>

public interface IMediaService
{
    void Play(string contentId);
}

public class MediaService : IMediaService
{
    public void Play(string contentId)
    {
        // Logic to stream the actual content
        Console.WriteLine($"Streaming content with ID: {contentId}");
    }
}

public class MediaServiceProxy : IMediaService
{
    private MediaService _mediaService;
    private string _subscriptionType;
    private string _userCountry;

    // Sample data for content restrictions
    private List<string> _premiumContent = new List<string> { "content2", "content3" };
    private List<string> _geoRestrictedContent = new List<string> { "content3" };

    public MediaServiceProxy(string subscriptionType, string userCountry)
    {
        _subscriptionType = subscriptionType;
        _userCountry = userCountry;
    }

    public void Play(string contentId)
    {
        if (CanAccessContent(contentId))
        {
            if (_mediaService == null)
            {
                _mediaService = new MediaService();
            }
            _mediaService.Play(contentId);
        }
        else
        {
            Console.WriteLine("Access denied to the requested content.");
        }
    }

    private bool CanAccessContent(string contentId)
    {
        if (_subscriptionType == "Free" && _premiumContent.Contains(contentId))
        {
            return false;
        }

        if (_geoRestrictedContent.Contains(contentId) && _userCountry != "US")
        {
            return false;
        }

        return true;
    }
}

//Client Code
//Testing Firewall Proxy Design Pattern
public class Program
{
    public static void Main1()
    {
        IMediaService user1 = new MediaServiceProxy("Free", "US");
        user1.Play("content1"); // This will stream the content
        user1.Play("content2"); // This will print "Access denied to the requested content."

        IMediaService user2 = new MediaServiceProxy("Premium", "UK");
        user2.Play("content3"); // This will print "Access denied to the requested content."
        Console.ReadKey();
    }
}