using System;
using System.Threading.Tasks;

namespace SmartReferenceProxyDesignPattern3;

/// <summary>
/// Suppose you are developing a photo viewer application that displays high-resolution images from a remote server. 
/// Loading all high-res images simultaneously can be resource-intensive and slow, especially with limited bandwidth. 
/// Instead, the application can load a lightweight placeholder image immediately and then lazily fetch the high-res image in the background.


/// </summary>

//IImage (Subject)
public interface IImage
{
    void Display();
}

//HighResolutionImage (RealSubject)
public class HighResolutionImage : IImage
{
    private string _filePath;

    public HighResolutionImage(string filePath)
    {
        _filePath = filePath;
        LoadImageFromDisk(); // Simulating loading the image from a remote server or disk.
    }

    private void LoadImageFromDisk()
    {
        Console.WriteLine($"Loading HighResolutionImage from: {_filePath}");
        // Logic to load the image (omitted for brevity).
    }

    public void Display()
    {
        Console.WriteLine($"Displaying HighResolutionImage from: {_filePath}");
    }
}

//ImageProxy (Proxy)
public class ImageProxy : IImage
{
    private string _filePath;
    private HighResolutionImage _highResImage;

    public ImageProxy(string filePath)
    {
        _filePath = filePath;
    }

    public void Display()
    {
        if (_highResImage == null)
        {
            Console.WriteLine("Displaying Placeholder Image.");
            LoadHighResolutionImageInBackground();
        }
        else
        {
            _highResImage.Display();
        }
    }

    private void LoadHighResolutionImageInBackground()
    {
        // Simulate background loading.
        Task.Run(() =>
        {
            _highResImage = new HighResolutionImage(_filePath);
            // Once loaded, you could notify the UI to refresh and display the actual image.
        });
    }
}

//Client Code
//Testing Smart Reference Proxy Design Pattern
public class Program
{
    public static void Main1()
    {
        IImage image = new ImageProxy("path_to_remote_image.jpg");
        image.Display(); // Initially displays the placeholder.
                         // After some delay, the high-res image will be loaded and displayed.
        Console.ReadKey();
    }
}