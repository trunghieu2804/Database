using System;
using System.Text.RegularExpressions;

namespace StrategyDesignPattern9;

/// <summary>
/// A chat application where users can opt for different types of text filtering: profanity filtering, link removal, or emoji removal. 
/// </summary>

//Strategy (Interface)
public interface ITextFilterStrategy
{
    string Filter(string text);
}

//Concrete Strategies
public class ProfanityFilter : ITextFilterStrategy
{
    public string Filter(string text)
    {
        // For simplicity, just replace a few words
        return text.Replace("badword", "***").Replace("offensive", "***");
    }
}

public class LinkRemovalFilter : ITextFilterStrategy
{
    public string Filter(string text)
    {
        // Logic to remove hyperlinks
        var regex = new Regex(@"http(s)?://([\w-]+\.)+[\w-]+(/[\w- ./?%&=]*)?");
        return regex.Replace(text, "[link removed]");
    }
}

public class EmojiRemovalFilter : ITextFilterStrategy
{
    public string Filter(string text)
    {
        // Logic to remove common emoji patterns (very simplified)
        return text.Replace(":)", "").Replace(":-)", "").Replace(":(", "");
    }
}

//Context
public class ChatProcessor
{
    private ITextFilterStrategy _filterStrategy;

    public ChatProcessor(ITextFilterStrategy filterStrategy)
    {
        _filterStrategy = filterStrategy;
    }

    public void SetFilterStrategy(ITextFilterStrategy filterStrategy)
    {
        _filterStrategy = filterStrategy;
    }

    public string ProcessMessage(string message)
    {
        return _filterStrategy.Filter(message);
    }
}

// Testing the Strategy Design Pattern
// Client Code
public class Client
{
    public static void Main1()
    {
        string message = "Hey! Here is a badword in this sentence. Visit http://example.com and enjoy :)";

        // Process with profanity filter
        ChatProcessor processor = new ChatProcessor(new ProfanityFilter());
        Console.WriteLine(processor.ProcessMessage(message));

        // Switch to link removal filter
        processor.SetFilterStrategy(new LinkRemovalFilter());
        Console.WriteLine(processor.ProcessMessage(message));

        // Switch to emoji removal filter
        processor.SetFilterStrategy(new EmojiRemovalFilter());
        Console.WriteLine(processor.ProcessMessage(message));

        Console.ReadKey();
    }
}