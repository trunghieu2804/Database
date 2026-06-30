using System;
namespace StrategyDesignPattern7;

/// <summary>
/// Image Compression. 
/// Assume you have an image editor application and want to offer the users multiple compression algorithms. 
/// </summary>

//Strategy (Interface)
public interface ICompressionStrategy
{
    void Compress(string fileName);
}

//Concrete Strategies
public class JPEGCompression : ICompressionStrategy
{
    public void Compress(string fileName)
    {
        // Logic to compress using JPEG (simplified for illustration)
        Console.WriteLine($"Compressing {fileName} using JPEG compression.");
    }
}

public class PNGCompression : ICompressionStrategy
{
    public void Compress(string fileName)
    {
        // Logic to compress using PNG
        Console.WriteLine($"Compressing {fileName} using PNG compression.");
    }
}

public class GIFCompression : ICompressionStrategy
{
    public void Compress(string fileName)
    {
        // Logic to compress using GIF
        Console.WriteLine($"Compressing {fileName} using GIF compression.");
    }
}

//Context
public class ImageEditor
{
    private ICompressionStrategy _compressionStrategy;

    public ImageEditor(ICompressionStrategy compressionStrategy)
    {
        _compressionStrategy = compressionStrategy;
    }

    public void SaveImage(string fileName)
    {
        _compressionStrategy.Compress(fileName);
    }
}

// Testing the Strategy Design Pattern
// Client Code
public class Client
{
    public static void Main1()
    {
        string imageName = "sampleImage";

        // Save image using JPEG Compression
        ImageEditor editor = new ImageEditor(new JPEGCompression());
        editor.SaveImage(imageName);

        // Save image using PNG Compression
        editor = new ImageEditor(new PNGCompression());
        editor.SaveImage(imageName);

        // Save image using GIF Compression
        editor = new ImageEditor(new GIFCompression());
        editor.SaveImage(imageName);

        Console.ReadKey();
    }
}