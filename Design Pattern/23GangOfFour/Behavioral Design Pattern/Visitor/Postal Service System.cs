using System;
namespace VisitorDesignPattern2;

/// <summary>
/// Let’s illustrate the Visitor pattern with the postal service system that handles various mail packages. 
/// You might want to determine the postage cost for different types of packages based on weight and dimensions. 
/// Later, you might want to introduce functionality to display customs instructions for international shipments. 
/// The Visitor pattern allows you to easily add these varied operations without modifying the package classes.
/// 
/// The benefit of using the Visitor pattern here is the separation of operations (calculating postage, providing customs instructions) from the actual mail packages. 
/// A new visitor can be created without modifying the existing package classes if the postal service introduces new operations (like special handling instructions).
/// </summary>

// Element Interface
interface IMailPackage
{
    void Accept(IPackageVisitor packageVisitor);
}

// Concrete Elements
class Letter : IMailPackage
{
    public double Weight { get; } = 0.05;

    public void Accept(IPackageVisitor packageVisitor)
    {
        packageVisitor.Visit(this);
    }
}

class Parcel : IMailPackage
{
    public double Weight { get; } = 1.5;

    public void Accept(IPackageVisitor packageVisitor)
    {
        packageVisitor.Visit(this);
    }
}

class InternationalPackage : IMailPackage
{
    public double Weight { get; } = 3.0;

    public void Accept(IPackageVisitor packageVisitor)
    {
        packageVisitor.Visit(this);
    }
}

// Visitor Interface
interface IPackageVisitor
{
    void Visit(Letter letter);
    void Visit(Parcel parcel);
    void Visit(InternationalPackage internationalPackage);
}

// Concrete Visitor to compute postage cost
class PostageVisitor : IPackageVisitor
{
    public double TotalPostage { get; private set; } = 0;

    public void Visit(Letter letter)
    {
        TotalPostage += letter.Weight * 0.5; // Example rate
    }

    public void Visit(Parcel parcel)
    {
        TotalPostage += parcel.Weight * 2; // Example rate
    }

    public void Visit(InternationalPackage internationalPackage)
    {
        TotalPostage += internationalPackage.Weight * 5; // Higher rate for international packages
    }
}

// Concrete Visitor to show customs instructions
class CustomsVisitor : IPackageVisitor
{
    public void Visit(Letter letter)
    {
        Console.WriteLine("No customs instructions for letters.");
    }

    public void Visit(Parcel parcel)
    {
        Console.WriteLine("Regular customs check for parcels.");
    }

    public void Visit(InternationalPackage internationalPackage)
    {
        Console.WriteLine("Special customs instructions for international packages.");
    }
}

// Testing the Visitor Design Pattern
// Client Code
public class Client
{
    public static void Main1()
    {
        var packages = new IMailPackage[]
        {
        new Letter(),
        new Parcel(),
        new InternationalPackage()
        };

        var postageVisitor = new PostageVisitor();
        var customsVisitor = new CustomsVisitor();

        foreach (var package in packages)
        {
            package.Accept(postageVisitor);
            package.Accept(customsVisitor);
        }

        Console.WriteLine($"Total Postage Cost: {postageVisitor.TotalPostage}");
        Console.ReadKey();
    }
}