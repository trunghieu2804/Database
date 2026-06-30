using System;
namespace CommandDesignPattern7;

/// <summary>
/// In a music player application, users can perform several actions, such as playing a song, pausing the playback, and skipping to the next track. 
/// Each of these actions can be encapsulated as a command.
/// </summary>

//Command Interface
public interface IMusicCommand
{
    void Execute();
}

//Receiver - MusicPlayer
public class MusicPlayer
{
    public void Play()
    {
        Console.WriteLine("Playing the song.");
    }

    public void Pause()
    {
        Console.WriteLine("Pausing the song.");
    }

    public void Skip()
    {
        Console.WriteLine("Skipping to the next song.");
    }
}

//Concrete Commands
public class PlayCommand : IMusicCommand
{
    private MusicPlayer _player;

    public PlayCommand(MusicPlayer player)
    {
        _player = player;
    }

    public void Execute()
    {
        _player.Play();
    }
}

public class PauseCommand : IMusicCommand
{
    private MusicPlayer _player;

    public PauseCommand(MusicPlayer player)
    {
        _player = player;
    }

    public void Execute()
    {
        _player.Pause();
    }
}

public class SkipCommand : IMusicCommand
{
    private MusicPlayer _player;

    public SkipCommand(MusicPlayer player)
    {
        _player = player;
    }

    public void Execute()
    {
        _player.Skip();
    }
}

//Invoker - MusicRemote
public class MusicRemote
{
    private IMusicCommand _command;

    public void SetCommand(IMusicCommand command)
    {
        _command = command;
    }

    public void PressButton()
    {
        _command.Execute();
    }
}

// Testing the Command Design Pattern
// Client Code
public class Program
{
    public static void Main1()
    {
        // Receiver
        MusicPlayer player = new MusicPlayer();

        // Invoker
        MusicRemote remote = new MusicRemote();

        // Play song
        remote.SetCommand(new PlayCommand(player));
        remote.PressButton();

        // Pause playback
        remote.SetCommand(new PauseCommand(player));
        remote.PressButton();

        // Skip to next song
        remote.SetCommand(new SkipCommand(player));
        remote.PressButton();

        Console.ReadKey();
    }
}