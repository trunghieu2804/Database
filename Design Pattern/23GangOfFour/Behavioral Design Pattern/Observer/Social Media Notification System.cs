using System;
using System.Collections.Generic;

namespace ObserverDesignPattern4;

/// <summary>
/// a social media platform where users can follow other users and get notified when someone they follow posts new content. 
/// Imagine a platform similar to Twitter where users can post messages (tweets), and followers get notified of these messages.
/// </summary>


public class Program
{
    public static void Main1()
    {
        User Pranaya = new User("Pranaya");
        User Rout = new User("Rout");

        Follower Anurag = new Follower("Anurag");
        Follower Mohanty = new Follower("Mohanty");

        Pranaya.Follow(Anurag); // Anurag follows Pranaya
        Rout.Follow(Anurag);   // Anurag follows Rout
        Pranaya.Follow(Mohanty);   // Mohanty follows Pranaya

        Pranaya.PostMessage("Hello from Pranaya!");
        Rout.PostMessage("Rout's first post.");

        Console.ReadKey();
    }
}

// Observer Interface
public interface IFollower
{
    void Update(User user, string message);
}

// Concrete Observer: Follower
public class Follower : IFollower
{
    public string Name { get; private set; }

    public Follower(string name)
    {
        Name = name;
    }

    public void Update(User user, string message)
    {
        Console.WriteLine($"{Name} received a new post from {user.Name}: {message}");
    }
}

// Subject Interface
public interface IUser
{
    void Follow(IFollower follower);
    void Unfollow(IFollower follower);
    void NotifyFollowers(string message);
}

// Concrete Subject: User
public class User : IUser
{
    public string Name { get; private set; }
    private List<IFollower> _followers = new List<IFollower>();

    public User(string name)
    {
        Name = name;
    }

    public void Follow(IFollower follower)
    {
        _followers.Add(follower);
    }

    public void Unfollow(IFollower follower)
    {
        _followers.Remove(follower);
    }

    public void PostMessage(string message)
    {
        Console.WriteLine($"{Name} posted: {message}");
        NotifyFollowers(message);
    }

    public void NotifyFollowers(string message)
    {
        foreach (var follower in _followers)
        {
            follower.Update(this, message);
        }
    }
}    