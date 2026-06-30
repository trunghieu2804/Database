using System;
namespace PrototypeDesignPattern
{
    /// <summary>
    /// Graphics editors often involve objects (like shapes) that users may want to replicate with slight modifications, making the Prototype pattern a natural fit.
    /// Here’s how this could be implemented in a simple graphics editor scenario:
    ///   - Scenario: Imagine a graphics editor where users can draw shapes and replicate (clone) these shapes to create patterns or designs.
    ///   - Objective: Allow users to clone a drawn shape and modify its properties (like position or color) without altering the original shape.
    /// </summary>
    /// 
    /// 
    //Prototype - IShapePrototype Interface
    public interface IShapePrototype
    {
        IShapePrototype Clone();
    }

    //Concrete Prototype - Circle Class
    public class Circle : IShapePrototype
    {
        public int X { get; set; }  // X-coordinate of the circle's center
        public int Y { get; set; }  // Y-coordinate of the circle's center
        public int Radius { get; set; }
        public string Color { get; set; }

        public IShapePrototype Clone()
        {
            return new Circle
            {
                X = this.X,
                Y = this.Y,
                Radius = this.Radius,
                Color = this.Color
            };
        }

        public void Display()
        {
            Console.WriteLine($"Circle at ({X}, {Y}) | Radius: {Radius} | Color: {Color}");
        }
    }
    
    //Client Code
    //Testing the Prototype Design Pattern
    public class Program6
    {
        public static void Main1()
        {
            // User creates a circle in the graphics editor
            Circle originalCircle = new Circle
            {
                X = 5,
                Y = 5,
                Radius = 10,
                Color = "Red"
            };

            Console.WriteLine("Original Circle:");
            originalCircle.Display();

            // The user decides to clone the circle and place it at a different location
            Circle clonedCircle = (Circle)originalCircle.Clone();
            clonedCircle.X = 20;
            clonedCircle.Y = 20;

            Console.WriteLine("Cloned Circle with Different Position:");
            clonedCircle.Display();

            Console.ReadKey();
        }
    }
}