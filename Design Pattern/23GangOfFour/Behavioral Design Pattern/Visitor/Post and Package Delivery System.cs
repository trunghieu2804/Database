using System;
namespace VisitorDesignPattern8;

/// <summary>
/// different types of deliveries might need different operations like customs checking, weight verification, or packaging.
/// 
/// - Deliveries (Elements): Letter, Parcel, HeavyDuty
/// - Operations (Visitors): Customs Check, Weight Verification, Packaging
/// </summary>

// Element Interface
public interface IDelivery
{
    void Accept(IDeliveryOperation operation);
}

// Concrete Elements
public class Letter : IDelivery
{
    public void Accept(IDeliveryOperation operation)
    {
        operation.PerformOperation(this);
    }
}

public class Parcel : IDelivery
{
    public void Accept(IDeliveryOperation operation)
    {
        operation.PerformOperation(this);
    }
}

public class HeavyDuty : IDelivery
{
    public void Accept(IDeliveryOperation operation)
    {
        operation.PerformOperation(this);
    }
}

// Visitor Interface
public interface IDeliveryOperation
{
    void PerformOperation(Letter letter);
    void PerformOperation(Parcel parcel);
    void PerformOperation(HeavyDuty heavyDuty);
}

// Concrete Visitor for Customs Check
public class CustomsCheck : IDeliveryOperation
{
    public void PerformOperation(Letter letter)
    {
        Console.WriteLine("Customs check on a letter. Quick glance.");
    }

    public void PerformOperation(Parcel parcel)
    {
        Console.WriteLine("Customs check on a parcel. More detailed.");
    }

    public void PerformOperation(HeavyDuty heavyDuty)
    {
        Console.WriteLine("Customs check on heavy-duty. Intensive check.");
    }
}

// Concrete Visitor for Weight Verification
public class WeightVerification : IDeliveryOperation
{
    public void PerformOperation(Letter letter)
    {
        Console.WriteLine("Verified weight for a letter. Lightweight!");
    }

    public void PerformOperation(Parcel parcel)
    {
        Console.WriteLine("Verified weight for a parcel.");
    }

    public void PerformOperation(HeavyDuty heavyDuty)
    {
        Console.WriteLine("Verified weight for heavy-duty. It's quite heavy!");
    }
}

// Concrete Visitor for Packaging
public class Packaging : IDeliveryOperation
{
    public void PerformOperation(Letter letter)
    {
        Console.WriteLine("Packaging a letter in an envelope.");
    }

    public void PerformOperation(Parcel parcel)
    {
        Console.WriteLine("Packaging a parcel in a box.");
    }

    public void PerformOperation(HeavyDuty heavyDuty)
    {
        Console.WriteLine("Packaging heavy-duty with extra care and layers.");
    }
}

// Testing the Visitor Design Pattern
// Client Code
public class Client
{
    public static void Main1()
    {
        IDelivery[] deliveries = [
        new Letter(),
        new Parcel(),
        new HeavyDuty()
    ];

        IDeliveryOperation customsCheck = new CustomsCheck();
        IDeliveryOperation weightVerification = new WeightVerification();
        IDeliveryOperation packaging = new Packaging();

        Console.WriteLine("=== Customs Check ===");
        foreach (var delivery in deliveries)
        {
            delivery.Accept(customsCheck);
        }

        Console.WriteLine("\n=== Weight Verification ===");
        foreach (var delivery in deliveries)
        {
            delivery.Accept(weightVerification);
        }

        Console.WriteLine("\n=== Packaging ===");
        foreach (var delivery in deliveries)
        {
            delivery.Accept(packaging);
        }

        Console.ReadKey();
    }
}