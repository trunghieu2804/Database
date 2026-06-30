using System;
namespace TemplateMethodDesignPattern3;

/// <summary>
/// Imagine you have a tool that converts documents from one format to another. The general process might look like this:
/// 
///     - Load the source document.
///     - Parse the document’s content.
///     - Convert the content to the desired format.
///     - Save the converted content to a new file.
/// 
/// The overall structure of the process remains the same, but the specifics of parsing, conversion, and saving depend on the target format, be it PDF, DOCX, TXT, etc.
/// </summary>

//Abstract Class(Template)
public abstract class DocumentConverter
{
    // The template method
    public void ConvertDocument(string filePath)
    {
        LoadDocument(filePath);
        ParseContent();
        ConvertToTargetFormat();
        SaveConvertedDocument();
    }

    private void LoadDocument(string filePath)
    {
        Console.WriteLine($"Loading document from {filePath}.");
    }

    protected abstract void ParseContent();
    protected abstract void ConvertToTargetFormat();
    protected abstract void SaveConvertedDocument();
}

//Concrete Implementations:
//For converting to PDF
public class PdfConverter : DocumentConverter
{
    protected override void ParseContent()
    {
        Console.WriteLine("Parsing content for PDF conversion.");
    }

    protected override void ConvertToTargetFormat()
    {
        Console.WriteLine("Converting content to PDF format.");
    }

    protected override void SaveConvertedDocument()
    {
        Console.WriteLine("Saving document as PDF.");
    }
}

//For converting to TXT
public class TxtConverter : DocumentConverter
{
    protected override void ParseContent()
    {
        Console.WriteLine("Parsing content for TXT conversion.");
    }

    protected override void ConvertToTargetFormat()
    {
        Console.WriteLine("Converting content to plain text format.");
    }

    protected override void SaveConvertedDocument()
    {
        Console.WriteLine("Saving document as TXT.");
    }
}

// Testing the Template Method Design Pattern
// Client Code
public class Program
{
    public static void Main1()
    {
        Console.WriteLine("Converting to PDF:");
        DocumentConverter pdfConverter = new PdfConverter();
        pdfConverter.ConvertDocument("source.docx");

        Console.WriteLine("\nConverting to TXT:");
        DocumentConverter txtConverter = new TxtConverter();
        txtConverter.ConvertDocument("source.docx");

        Console.ReadKey();
    }
}