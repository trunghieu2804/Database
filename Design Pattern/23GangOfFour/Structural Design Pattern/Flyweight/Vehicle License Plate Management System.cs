using System;
using System.Collections.Generic;

namespace FlyweightDesignPattern4
{
    /// <summary>
    /// Let’s consider a real-time scenario of a Vehicle License Plate Management System. 
    /// Each vehicle in a country or region might have a unique license plate, but the format or template of the license plate might be the same across many vehicles. 
    /// The format can have patterns like “XXX-0000”, “XX-00-XX”, etc., where X represents letters and 0 represents numbers.
    /// 
    /// - Shared State (Intrinsic state): The prefix representing the state or region.
    /// - Unique State (Extrinsic state): The unique number for each vehicle.
    /// </summary>
    /// 
    // Flyweight: LicensePlatePrefix holds the shared properties
    public class LicensePlatePrefix
    {
        public string StateOrRegion { get; }

        public LicensePlatePrefix(string stateOrRegion)
        {
            StateOrRegion = stateOrRegion;
        }

        public void DisplayPrefix()
        {
            Console.WriteLine($"Prefix: {StateOrRegion}");
        }
    }

    // Flyweight Factory
    public class PrefixFactory
    {
        private readonly Dictionary<string, LicensePlatePrefix> _prefixes = new Dictionary<string, LicensePlatePrefix>();

        public LicensePlatePrefix GetPrefix(string stateOrRegion)
        {
            if (!_prefixes.ContainsKey(stateOrRegion))
            {
                _prefixes[stateOrRegion] = new LicensePlatePrefix(stateOrRegion);
            }

            return _prefixes[stateOrRegion];
        }
    }

    // The ConcreteFlyweight class with external states.
    public class LicensePlate
    {
        private readonly LicensePlatePrefix _prefix;
        public int UniqueNumber { get; }

        public LicensePlate(int uniqueNumber, LicensePlatePrefix prefix)
        {
            UniqueNumber = uniqueNumber;
            _prefix = prefix;
        }

        public void DisplayPlate()
        {
            _prefix.DisplayPrefix();
            Console.WriteLine($"Unique Number: {UniqueNumber}");
        }
    }

    // Client
    class LicensePlateSystem
    {
        private readonly List<LicensePlate> _plates = new List<LicensePlate>();
        private readonly PrefixFactory _prefixFactory = new PrefixFactory();

        public void RegisterVehicle(string stateOrRegion, int uniqueNumber)
        {
            var prefix = _prefixFactory.GetPrefix(stateOrRegion);
            _plates.Add(new LicensePlate(uniqueNumber, prefix));
        }

        public void DisplayAllPlates()
        {
            foreach (var plate in _plates)
            {
                plate.DisplayPlate();
                Console.WriteLine("-----");
            }
        }
    }

    // Client Usage
    //Testing the Flyweight Design Pattern 
    public class Program
    {
        public static void Main()
        {
            var plateSystem = new LicensePlateSystem();

            plateSystem.RegisterVehicle("NY", 12345);
            plateSystem.RegisterVehicle("CA", 67890);
            plateSystem.RegisterVehicle("NY", 54321);

            plateSystem.DisplayAllPlates();

            Console.ReadKey();
        }
    }
}