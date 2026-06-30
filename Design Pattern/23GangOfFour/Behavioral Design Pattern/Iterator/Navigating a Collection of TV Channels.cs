using System;
using System.Collections.Generic;

namespace IteratorDesignPattern4;

/// <summary>
/// Consider a television remote control. You can browse channels one by one without knowing the specifics of how channels are stored, organized, or transmitted. 
/// We can design a simple “Channel Collection” and allow the user to iterate using an iterator.
/// </summary>


//Channel and ChannelType
public enum ChannelType
{
    News,
    Sports,
    Movies,
    Music
}

public class Channel
{
    public double Frequency { get; private set; }
    public ChannelType Type { get; private set; }

    public Channel(double frequency, ChannelType type)
    {
        Frequency = frequency;
        Type = type;
    }
}

//Iterator Interface
public interface IIterator
{
    bool HasNext();
    Channel Next();
}

//Collection Interface
public interface IChannelCollection
{
    void AddChannel(Channel c);
    void RemoveChannel(Channel c);
    IIterator GetIterator();
}

//Concrete Collection and Iterator
public class ChannelCollection : IChannelCollection
{
    private List<Channel> _channelsList;

    public ChannelCollection()
    {
        _channelsList = new List<Channel>();
    }

    public void AddChannel(Channel c)
    {
        _channelsList.Add(c);
    }

    public void RemoveChannel(Channel c)
    {
        _channelsList.Remove(c);
    }

    public IIterator GetIterator()
    {
        return new ChannelIterator(_channelsList);
    }

    private class ChannelIterator : IIterator
    {
        private readonly List<Channel> _channels;
        private int _position;

        public ChannelIterator(List<Channel> channels)
        {
            _channels = channels;
        }

        public bool HasNext()
        {
            return _position < _channels.Count;
        }

        public Channel Next()
        {
            Channel channel = _channels[_position];
            _position++;
            return channel;
        }
    }
}

//Client Code
public class Program
{
    static void Main1()
    {
        var channelsCollection = new ChannelCollection();
        channelsCollection.AddChannel(new Channel(98.5, ChannelType.News));
        channelsCollection.AddChannel(new Channel(99.2, ChannelType.Music));
        channelsCollection.AddChannel(new Channel(100.7, ChannelType.Sports));

        var iterator = channelsCollection.GetIterator();

        while (iterator.HasNext())
        {
            Channel c = iterator.Next();
            Console.WriteLine($"Frequency: {c.Frequency}, Type: {c.Type}");
        }

        Console.ReadLine();
    }
}