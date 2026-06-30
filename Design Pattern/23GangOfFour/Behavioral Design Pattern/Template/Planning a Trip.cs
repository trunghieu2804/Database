using System;
namespace TemplateMethodDesignPattern9;

/// <summary>
/// Every trip, be it a business trip or a vacation, usually involves a sequence of steps like deciding the destination, booking transportation, reserving accommodations, packing, and finally setting off. 
/// However, the details of some of these steps differ based on the nature of the trip.
/// </summary>

//Abstract Class(Template)
public abstract class TripPlanner
{
    // Template method
    public void PlanTrip()
    {
        DecideDestination();
        BookTransport();
        ReserveAccommodations();
        Pack();
        BeginJourney();
    }

    private void DecideDestination()
    {
        Console.WriteLine("Deciding the destination...");
    }

    protected abstract void BookTransport();
    protected abstract void ReserveAccommodations();

    private void Pack()
    {
        Console.WriteLine("Packing essentials for the trip...");
    }

    private void BeginJourney()
    {
        Console.WriteLine("Setting off for the journey...");
    }
}

//Concrete Implementations:
//For Business Trip
public class BusinessTrip : TripPlanner
{
    protected override void BookTransport()
    {
        Console.WriteLine("Booking a business class flight ticket...");
    }

    protected override void ReserveAccommodations()
    {
        Console.WriteLine("Reserving a room in a business hotel...");
    }
}

//For Vacation Trip
public class VacationTrip : TripPlanner
{
    protected override void BookTransport()
    {
        Console.WriteLine("Booking economy class flight or train tickets...");
    }

    protected override void ReserveAccommodations()
    {
        Console.WriteLine("Reserving a beach resort or a vacation rental...");
    }
}

// Testing the Template Method Design Pattern
// Client Code
public class Program
{
    public static void Main1()
    {
        Console.WriteLine("Planning a Business Trip:");
        TripPlanner businessTrip = new BusinessTrip();
        businessTrip.PlanTrip();

        Console.WriteLine("\nPlanning a Vacation Trip:");
        TripPlanner vacation = new VacationTrip();
        vacation.PlanTrip();

        Console.ReadKey();
    }
}