using System;
namespace FirewallProxyDesignPattern3;

/// <summary>
/// A basic document access system. In this example, consider a company that uses a document storage system. 
/// Documents can have different levels of sensitivity: Public, Confidential, and top secret. 
/// Employees also have access levels, and the system should ensure they can only access documents appropriate for their clearance level.
/// </summary>

// Define the Subject interface
public interface IDocument
{
    string ReadContent();
}

// RealSubject class
public class Document : IDocument
{
    private string _content;
    private string _sensitivity;

    public Document(string content, string sensitivity)
    {
        _content = content;
        _sensitivity = sensitivity;
    }

    public string Sensitivity => _sensitivity;

    public string ReadContent()
    {
        return _content;
    }
}

// Proxy class
public class DocumentProxy : IDocument
{
    private Document _document;
    private string _employeeAccessLevel;

    public DocumentProxy(string content, string sensitivity, string employeeAccessLevel)
    {
        _document = new Document(content, sensitivity);
        _employeeAccessLevel = employeeAccessLevel;
    }

    public string ReadContent()
    {
        if (CanAccessDocument())
        {
            return _document.ReadContent();
        }
        else
        {
            return "Access Denied!";
        }
    }

    private bool CanAccessDocument()
    {
        return _document.Sensitivity switch
        {
            "Public" => true,
            "Confidential" => _employeeAccessLevel == "Manager" || _employeeAccessLevel == "Executive",
            "Top-Secret" => _employeeAccessLevel == "Executive",
            _ => false,
        };
    }
}

//Client Code
//Testing Firewall Proxy Design Pattern
public class Program
{
    public static void Main1()
    {
        IDocument publicDocument = new DocumentProxy("This is a public document.", "Public", "Employee");
        Console.WriteLine(publicDocument.ReadContent()); // This will print the content

        IDocument confidentialDocument = new DocumentProxy("This is a confidential document.", "Confidential", "Employee");
        Console.WriteLine(confidentialDocument.ReadContent()); // This will print "Access Denied!"

        IDocument topSecretDocument = new DocumentProxy("This is a top-secret document.", "Top-Secret", "Executive");
        Console.WriteLine(topSecretDocument.ReadContent()); // This will print the content
        Console.ReadKey();
    }
}