using System;
namespace StateDesignPattern6;

/// <summary>
/// Suppose you’re designing an audio player. It can have multiple states like “Playing”, “Paused”, “Stopped”, and “Locked”.
/// 
/// - State Interface: Defines operations like “Play”, “Stop”, “Lock”, and “Next”.
/// - Concrete State Classes: Implement the State interface for each audio player state.
/// - Context: Represents the audio player.
/// </summary>

// State Interface
public interface IPlayerState
{
    void Play();
    void Stop();
    void Lock();
    void Next();
}

// Concrete State Classes
public class Playing : IPlayerState
{
    public void Play() => Console.WriteLine("Already playing!");
    public void Stop() => Console.WriteLine("Stopped the player.");
    public void Lock() => Console.WriteLine("Player locked while playing.");
    public void Next() => Console.WriteLine("Switched to the next track.");
}

public class Paused : IPlayerState
{
    public void Play() => Console.WriteLine("Resumed playing.");
    public void Stop() => Console.WriteLine("Stopped the player.");
    public void Lock() => Console.WriteLine("Player locked while paused.");
    public void Next() => Console.WriteLine("Switched to the next track.");
}

public class Stopped : IPlayerState
{
    public void Play() => Console.WriteLine("Started playing from the beginning.");
    public void Stop() => Console.WriteLine("Already stopped!");
    public void Lock() => Console.WriteLine("Player is locked and stopped.");
    public void Next() => Console.WriteLine("Can't switch, the player is stopped.");
}

public class Locked : IPlayerState
{
    public void Play() => Console.WriteLine("Unlock the player first.");
    public void Stop() => Console.WriteLine("Unlock the player first.");
    public void Lock() => Console.WriteLine("Already locked!");
    public void Next() => Console.WriteLine("Unlock the player first.");
}

// Context
public class AudioPlayer
{
    private IPlayerState _currentState = new Stopped();

    public void SetState(IPlayerState state) => _currentState = state;

    public void Play() => _currentState.Play();
    public void Stop() => _currentState.Stop();
    public void Lock() => _currentState.Lock();
    public void Next() => _currentState.Next();
}

// Testing the State Pattern
public class Program
{
    public static void Main1()
    {
        AudioPlayer audioPlayer = new AudioPlayer();

        audioPlayer.Play();
        audioPlayer.Stop();
        
        audioPlayer.SetState(new Paused());
        audioPlayer.Play();  
        audioPlayer.Next(); 
        audioPlayer.Lock();
        
        Console.ReadKey();
    }
}