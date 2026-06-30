using System;
namespace PrototypeDesignPattern
{
    //Prototype - IRoomPrototype Interface
    public interface IRoomPrototype
    {
        IRoomPrototype Clone();
    }

    //Concrete Prototype - Room Class
    public class Room : IRoomPrototype
    {
        public int NumberOfDoors { get; set; }
        public int NumberOfWindows { get; set; }
        public string FloorType { get; set; }
        public string WallColor { get; set; }

        public IRoomPrototype Clone()
        {
            // Using MemberwiseClone for simplicity, which is a shallow copy.
            return (IRoomPrototype)this.MemberwiseClone();
        }

        public override string ToString()
        {
            return $"Room with {NumberOfDoors} doors, {NumberOfWindows} windows, {FloorType} floor, and {WallColor} walls.";
        }
    }
    
    //Client Code
    //Testing the Prototype Design Pattern
    public class Program2
    {
        public static void Main1()
        {
            // Standard room template
            Room standardRoom = new Room
            {
                NumberOfDoors = 1,
                NumberOfWindows = 2,
                FloorType = "Hardwood",
                WallColor = "White"
            };

            Console.WriteLine("Standard Room:");
            Console.WriteLine(standardRoom);

            // Client wants a similar room but with tiles and an extra window.
            Room customRoom = (Room)standardRoom.Clone();
            customRoom.FloorType = "Tiles";
            customRoom.NumberOfWindows = 3;

            Console.WriteLine("\nCustomized Room:");
            Console.WriteLine(customRoom);

            Console.ReadKey();
        }
    }
}