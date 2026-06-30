using System;
namespace StateDesignPattern5;

/// <summary>
/// In a document management system, we have a document that can be in one of several states, such as “Draft”, “Review”, “Approved”, or “Rejected”.
/// 
/// - State Interface: This defines operations like “Publish”, “Modify”, and “Archive”.
/// - Concrete State Classes: These implement the State interface for each document state.
/// - Context: Represents the document.
/// </summary>

// State Interface
public interface IDocumentState
{
    void Publish();
    void Modify(string content);
    void Archive();
}

// Concrete State Classes
public class Draft : IDocumentState
{
    public void Publish()
    {
        Console.WriteLine("Document is now in review.");
    }

    public void Modify(string content)
    {
        Console.WriteLine($"Document modified with content: {content}");
    }

    public void Archive()
    {
        Console.WriteLine("Draft cannot be archived.");
    }
}

public class Review : IDocumentState
{
    public void Publish()
    {
        Console.WriteLine("Document is approved and published.");
    }

    public void Modify(string content)
    {
        Console.WriteLine("Document under review cannot be modified.");
    }

    public void Archive()
    {
        Console.WriteLine("Document under review is archived.");
    }
}

public class Approved : IDocumentState
{
    public void Publish()
    {
        Console.WriteLine("Document is already published.");
    }

    public void Modify(string content)
    {
        Console.WriteLine("Published document modified with content: " + content);
    }

    public void Archive()
    {
        Console.WriteLine("Published document is archived.");
    }
}

public class Rejected : IDocumentState
{
    public void Publish()
    {
        Console.WriteLine("Rejected document cannot be published.");
    }

    public void Modify(string content)
    {
        Console.WriteLine($"Rejected document modified with content: {content}");
    }

    public void Archive()
    {
        Console.WriteLine("Rejected document is archived.");
    }
}

// Context
public class Document
{
    private IDocumentState _currentState;

    public Document()
    {
        // Initial state
        _currentState = new Draft();
    }

    public void SetState(IDocumentState state)
    {
        _currentState = state;
    }

    public void Publish()
    {
        _currentState.Publish();
    }

    public void Modify(string content)
    {
        _currentState.Modify(content);
    }

    public void Archive()
    {
        _currentState.Archive();
    }
}

// Testing the State Pattern
public class Program
{
    public static void Main5()
    {
        Document doc = new Document();

        doc.Publish();  // Output: Document is now in review.
        doc.Archive();  // Output: Document under review is archived.

        doc.SetState(new Approved());
        doc.Publish();  // Output: Document is already published.
        doc.Modify("New updates");  // Output: Published document modified with content: New updates

        doc.SetState(new Rejected());
        doc.Publish();  // Output: Rejected document cannot be published.

        Console.ReadKey();
    }
}