using System;
using System.Collections.Generic;

namespace IteratorDesignPattern1;

/// <summary>
/// browsing a music playlist where songs are stored in a particular order, and the user can sequentially traverse through the playlist. 
/// </summary>


/// <typeparam name="T"></typeparam>
//Iterator and Aggregate Interfaces
public interface IIterator<T>
{
    bool HasNext();
    T Next();
}

public interface IAggregate<T>
{
    IIterator<T> CreateIterator();
}

//Concrete Aggregate - Playlist
public class Playlist : IAggregate<Song>
{
    private List<Song> _songs = new List<Song>();

    public void AddSong(Song song)
    {
        _songs.Add(song);
    }

    public IIterator<Song> CreateIterator()
    {
        return new PlaylistIterator(this);
    }

    public int Count => _songs.Count;

    public Song this[int index] => _songs[index];
}

//Concrete Song Class
public class Song
{
    public string Title { get; set; }
    public string Artist { get; set; }

    public Song(string title, string artist)
    {
        Title = title;
        Artist = artist;
    }

    public override string ToString() => $"{Title} by {Artist}";
}

//Concrete Iterator - PlaylistIterator
public class PlaylistIterator : IIterator<Song>
{
    private readonly Playlist _playlist;
    private int _index = 0;

    public PlaylistIterator(Playlist playlist)
    {
        _playlist = playlist;
    }

    public bool HasNext()
    {
        return _index < _playlist.Count;
    }

    public Song Next()
    {
        return _playlist[_index++];
    }
}

//Client Code
public class Program
{
    static void Main1()
    {
        var myPlaylist = new Playlist();

        myPlaylist.AddSong(new Song("Title 1", "Artist 1"));
        myPlaylist.AddSong(new Song("Title 2", "Artist 2"));
        myPlaylist.AddSong(new Song("Title 3", "Artist 3"));

        IIterator<Song> iterator = myPlaylist.CreateIterator();
        while (iterator.HasNext())
        {
            Console.WriteLine(iterator.Next());
        }
        Console.ReadLine();
    }
}