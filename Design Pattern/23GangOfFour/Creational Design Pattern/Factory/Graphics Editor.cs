using System;
namespace FactoryDesignPattern
{
    //Define the Product Interface
    public interface IShape
    {
        void Draw();
    }

    //Concrete Implementations for the Products
    public class Circle : IShape
    {
        public void Draw()
        {
            Console.WriteLine("Drawing a Circle!");
        }
    }

    public class Rectangle : IShape
    {
        public void Draw()
        {
            Console.WriteLine("Drawing a Rectangle!");
        }
    }

    public class Triangle : IShape
    {
        public void Draw()
        {
            Console.WriteLine("Drawing a Triangle!");
        }
    }

    //Factory Class to Produce the Products
    public static class ShapeFactory
    {
        public static IShape CreateShape(string shapeType)
        {
            switch (shapeType.ToLower())
            {
                case "circle":
                    return new Circle();
                case "rectangle":
                    return new Rectangle();
                case "triangle":
                    return new Triangle();
                default:
                    throw new ArgumentException("Invalid shape type");
            }
        }
    }
    
    // Testing the Factory Design Pattern
    public class Program5
    {
        public static void Main1()
        {
            Console.WriteLine("Which shape would you like to draw? (circle, rectangle, triangle): ");
            string userChoice = Console.ReadLine();

            try
            {
                IShape chosenShape = ShapeFactory.CreateShape(userChoice);
                chosenShape.Draw();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.ReadKey();
        }
    }
}