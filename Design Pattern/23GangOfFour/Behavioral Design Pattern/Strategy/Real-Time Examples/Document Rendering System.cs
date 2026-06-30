using System;
namespace StrategyDesignPattern6;

/// <summary>
/// A Document Rendering System. 
/// Imagine a software that can export documents in formats like PDF, Markdown, or HTML.
/// </summary>

//Strategy (Interface)
public interface IDocumentRenderStrategy
{
    void RenderContent(string content);
}

//Concrete Strategies
public class PDFRenderStrategy : IDocumentRenderStrategy
{
    public void RenderContent(string content)
    {
        // Logic to render content as PDF (this is a simplification)
        Console.WriteLine($"Rendering content as PDF: {content}");
    }
}

public class MarkdownRenderStrategy : IDocumentRenderStrategy
{
    public void RenderContent(string content)
    {
        // Logic to render content as Markdown
        Console.WriteLine($"Rendering content as Markdown: {content}");
    }
}

public class HTMLRenderStrategy : IDocumentRenderStrategy
{
    public void RenderContent(string content)
    {
        // Logic to render content as HTML
        Console.WriteLine($"Rendering content as HTML: <div>{content}</div>");
    }
}

//Context
public class DocumentRenderer
{
    private IDocumentRenderStrategy _renderStrategy;

    public DocumentRenderer(IDocumentRenderStrategy renderStrategy)
    {
        _renderStrategy = renderStrategy;
    }

    public void Render(string content)
    {
        _renderStrategy.RenderContent(content);
    }
}

// Testing the Strategy Design Pattern
// Client Code
public class Client
{
    public static void Main1()
    {
        string documentContent = "This is a sample content for our document.";

        // Render as PDF
        DocumentRenderer renderer = new DocumentRenderer(new PDFRenderStrategy());
        renderer.Render(documentContent);

        // Render as Markdown
        renderer = new DocumentRenderer(new MarkdownRenderStrategy());
        renderer.Render(documentContent);

        // Render as HTML
        renderer = new DocumentRenderer(new HTMLRenderStrategy());
        renderer.Render(documentContent);

        Console.ReadKey();
    }
}