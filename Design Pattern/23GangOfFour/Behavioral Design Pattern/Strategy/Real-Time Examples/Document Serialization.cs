using System;
namespace StrategyDesignPattern10;

/// <summary>
/// Let’s explore the context of Document Serialization in an application that supports different serialization formats such as XML, JSON, and Binary.
/// </summary>

//Strategy (Interface)
public interface IDocumentSerializationStrategy
{
    void Serialize(string document, string outputPath);
}

//Concrete Strategies
public class XmlSerialization : IDocumentSerializationStrategy
{
    public void Serialize(string document, string outputPath)
    {
        // Logic for XML serialization (simplified for example)
        Console.WriteLine($"Serializing document {document} into XML format at {outputPath}.");
    }
}

public class JsonSerialization : IDocumentSerializationStrategy
{
    public void Serialize(string document, string outputPath)
    {
        // Logic for JSON serialization
        Console.WriteLine($"Serializing document {document} into JSON format at {outputPath}.");
    }
}

public class BinarySerialization : IDocumentSerializationStrategy
{
    public void Serialize(string document, string outputPath)
    {
        // Logic for Binary serialization
        Console.WriteLine($"Serializing document {document} into Binary format at {outputPath}.");
    }
}

//Context
public class DocumentProcessor
{
    private IDocumentSerializationStrategy _serializationStrategy;

    public DocumentProcessor(IDocumentSerializationStrategy serializationStrategy)
    {
        _serializationStrategy = serializationStrategy;
    }

    public void SetSerializationStrategy(IDocumentSerializationStrategy serializationStrategy)
    {
        _serializationStrategy = serializationStrategy;
    }

    public void ProcessDocument(string document, string outputPath)
    {
        _serializationStrategy.Serialize(document, outputPath);
    }
}

// Testing the Strategy Design Pattern
// Client Code
public class Client
{
    public static void Main1()
    {
        string documentContent = "This is a sample document content.";

        // Serialize using XML strategy
        DocumentProcessor processor = new DocumentProcessor(new XmlSerialization());
        processor.ProcessDocument(documentContent, "document.xml");

        // Switch to JSON serialization
        processor.SetSerializationStrategy(new JsonSerialization());
        processor.ProcessDocument(documentContent, "document.json");

        // Switch to Binary serialization
        processor.SetSerializationStrategy(new BinarySerialization());
        processor.ProcessDocument(documentContent, "document.bin");

        Console.ReadKey();
    }
}