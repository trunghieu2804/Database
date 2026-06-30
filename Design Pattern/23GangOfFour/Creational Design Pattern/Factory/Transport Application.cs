using System;
namespace FactoryDesignPattern
{
    //Define the Product Interface
    public interface ITransport
    {
        void StartRoute();
    }

    //Concrete Implementations for the Products
    public class Car : ITransport
    {
        public void StartRoute()
        {
            Console.WriteLine("Starting the journey with a car!");
            // Logic related to starting a car route
        }
    }

    public class Bus : ITransport
    {
        public void StartRoute()
        {
            Console.WriteLine("Starting the journey with a bus!");
            // Logic related to starting a bus route
        }
    }

    public class Bike : ITransport
    {
        public void StartRoute()
        {
            Console.WriteLine("Starting the journey with a bike!");
            // Logic related to starting a bike route
        }
    }

    //Factory Class to Produce the Products
    public static class TransportFactory
    {
        public static ITransport CreateTransport(string type)
        {
            switch (type.ToLower())
            {
                case "car":
                    return new Car();
                case "bus":
                    return new Bus();
                case "bike":
                    return new Bike();
                default:
                    throw new ArgumentException("Invalid transport type");
            }
        }
    }
    
    // Testing the Factory Design Pattern
    public class Program9
    {
        public static void Main1()
        {
            Console.WriteLine("Please enter the mode of transport (car, bus, bike): ");
            string userChoice = Console.ReadLine();

            try
            {
                ITransport chosenTransport = TransportFactory.CreateTransport(userChoice);
                chosenTransport.StartRoute();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.ReadKey();
        }
    }
}