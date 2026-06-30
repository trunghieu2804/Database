using System;
namespace StrategyDesignPattern1;

/// <summary>
/// Imagine you are building an image processing application that provides various image filters. 
/// Each filter is an algorithm that processes an image and gives a result. Some of the filters might be “Black and White”, “Sepia”, “Brightness Adjustment”, etc.
/// </summary>

// Assume Image is some pre-defined class for this example.
public class Image
{
    public string Path { get; set; }
    public string Alt { get; set; }
}

//Strategy (Interface)
public interface IFilterStrategy
{
    void ApplyFilter(Image image);
}

//Concrete Strategies
public class BlackAndWhiteFilter : IFilterStrategy
{
    public void ApplyFilter(Image image)
    {
        // Apply black and white filter logic to the image
        Console.WriteLine("Applying Black and White Filter");
    }
}

public class SepiaFilter : IFilterStrategy
{
    public void ApplyFilter(Image image)
    {
        // Apply sepia filter logic to the image
        Console.WriteLine("Applying Sepia Filter");
    }
}

public class BrightnessAdjustment : IFilterStrategy
{
    private int _level;

    public BrightnessAdjustment(int level)
    {
        _level = level;
    }

    public void ApplyFilter(Image image)
    {
        // Adjust the brightness of the image by the given level
        Console.WriteLine($"Adjusting Brightness by level: {_level}");
    }
}

//Context
public class ImageProcessor
{
    private IFilterStrategy _filter;

    public ImageProcessor(IFilterStrategy filter)
    {
        _filter = filter;
    }

    public void Process(Image image)
    {
        _filter.ApplyFilter(image);
    }
}

// Testing the Strategy Design Pattern
// Client Code
public class Client
{
    public static void Main1()
    {
        Image sampleImage = new Image(); 

        // Apply Black and White filter
        ImageProcessor processor = new ImageProcessor(new BlackAndWhiteFilter());
        processor.Process(sampleImage);

        // Apply Sepia filter
        processor = new ImageProcessor(new SepiaFilter());
        processor.Process(sampleImage);

        // Adjust brightness
        processor = new ImageProcessor(new BrightnessAdjustment(20)); // Increase brightness by level 20
        processor.Process(sampleImage);

        Console.ReadKey();
    }
}