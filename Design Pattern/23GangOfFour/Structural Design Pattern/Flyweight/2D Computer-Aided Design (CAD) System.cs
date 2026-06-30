using System;
using System.Collections.Generic;

namespace FlyweightDesignPattern3
{
    /// <summary>
    /// a 2D Computer-Aided Design (CAD) System where users can draw different shapes, like circles, rectangles, etc. 
    /// Each shape might have its own properties like color, pattern, and thickness. 
    /// The flyweight pattern can be applied for efficiency, especially when there are many similar shapes in a drawing.
    /// 
    /// - Shared State (Intrinsic state): The shape’s color, pattern, and thickness.
    /// - Unique State (Extrinsic state): The shape’s position (coordinates) and size.
    /// </summary>
    // Flyweight: ShapeStyle holds the shared properties
    public class ShapeStyle
    {
        public string Color { get; }
        public string Pattern { get; }
        public int Thickness { get; }

        public ShapeStyle(string color, string pattern, int thickness)
        {
            Color = color;
            Pattern = pattern;
            Thickness = thickness;
        }

        public void DisplayProperties()
        {
            Console.WriteLine($"Style [Color: {Color}, Pattern: {Pattern}, Thickness: {Thickness}]");
        }
    }

    // Flyweight Factory
    public class StyleFactory
    {
        private readonly Dictionary<string, ShapeStyle> _styles = new Dictionary<string, ShapeStyle>();

        public ShapeStyle GetStyle(string color, string pattern, int thickness)
        {
            var key = $"{color}_{pattern}_{thickness}";

            if (!_styles.ContainsKey(key))
            {
                _styles[key] = new ShapeStyle(color, pattern, thickness);
            }

            return _styles[key];
        }
    }

    // The ConcreteFlyweight class with external states.
    public class Circle
    {
        private readonly ShapeStyle _style;
        public int X { get; }
        public int Y { get; }
        public int Radius { get; }

        public Circle(int x, int y, int radius, ShapeStyle style)
        {
            X = x;
            Y = y;
            Radius = radius;
            _style = style;
        }

        public void Draw()
        {
            Console.WriteLine($"Drawing Circle at ({X}, {Y}) with Radius {Radius}");
            _style.DisplayProperties();
        }
    }

    // Client
    class CADSystem
    {
        private readonly List<Circle> _circles = new List<Circle>();
        private readonly StyleFactory _styleFactory = new StyleFactory();

        public void AddCircle(int x, int y, int radius, string color, string pattern, int thickness)
        {
            var style = _styleFactory.GetStyle(color, pattern, thickness);
            _circles.Add(new Circle(x, y, radius, style));
        }

        public void DrawAllShapes()
        {
            foreach (var circle in _circles)
            {
                circle.Draw();
            }
        }
    }

    // Client Usage
    //Testing the Flyweight Design Pattern 
    public class Program
    {
        public static void Main()
        {
            var cadSystem = new CADSystem();

            cadSystem.AddCircle(5, 5, 10, "Red", "Solid", 2);
            cadSystem.AddCircle(15, 15, 20, "Blue", "Dotted", 3);
            cadSystem.AddCircle(25, 25, 30, "Red", "Solid", 2);

            cadSystem.DrawAllShapes();

            Console.ReadKey();
        }
    }
}