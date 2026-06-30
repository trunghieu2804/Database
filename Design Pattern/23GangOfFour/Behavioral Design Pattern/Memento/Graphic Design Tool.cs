using System;
using System.Collections.Generic;
using System.Linq;

namespace MementoDesignPattern9;

/// <summary>
/// In graphic design software, users can draw shapes on a canvas. 
/// After performing various actions like moving shapes, coloring, resizing, etc., a user might want to revert some changes. 
/// The Memento pattern can facilitate this “undo” functionality.
/// </summary>

public class Circle : Shape
{
    public int Radius { get; set; }

    public override Shape Clone()
    {
        return new Circle { X = this.X, Y = this.Y, Radius = this.Radius };
    }
}

public class Rectangle : Shape
{
    public int Width { get; set; }
    public int Height { get; set; }

    public override Shape Clone()
    {
        return new Rectangle { X = this.X, Y = this.Y, Width = this.Width, Height = this.Height };
    }
}

//CanvasMemento - Captures the current state of the canvas.
public class CanvasMemento
{
    public List<Shape> Shapes { get; }

    public CanvasMemento(List<Shape> shapes)
    {
        // Deep clone the list of shapes for true snapshot
        this.Shapes = shapes.Select(s => s.Clone()).ToList();
    }
}

public abstract class Shape
{
    public int X { get; set; }
    public int Y { get; set; }

    // Other shape-specific properties and methods...

    public abstract Shape Clone();
}

//DesignCanvas - Represents the current state of the canvas and its drawn shapes.
public class DesignCanvas
{
    public List<Shape> Shapes { get; } = new List<Shape>();

    public CanvasMemento Save()
    {
        return new CanvasMemento(Shapes);
    }

    public void Restore(CanvasMemento memento)
    {
        Shapes.Clear();
        Shapes.AddRange(memento.Shapes.Select(s => s.Clone()));
    }
}

//CanvasHistory - Manages and keeps track of saved states of the canvas.
public class CanvasHistory
{
    private Stack<CanvasMemento> _history = new Stack<CanvasMemento>();

    public void Save(DesignCanvas canvas)
    {
        _history.Push(canvas.Save());
    }

    public CanvasMemento Undo()
    {
        return _history.Pop();
    }
}

// Testing the Memento Design Pattern
// Client Code
public class Client
{
    public static void Main1()
    {
        DesignCanvas canvas = new DesignCanvas();
        CanvasHistory history = new CanvasHistory();

        // Draw a shape on the canvas
        canvas.Shapes.Add(new Circle { X = 10, Y = 10, Radius = 5 });
        history.Save(canvas);

        // Modify the canvas by adding another shape
        canvas.Shapes.Add(new Rectangle { X = 20, Y = 20, Width = 10, Height = 5 });

        Console.WriteLine($"Shapes count after adding rectangle: {canvas.Shapes.Count}");
        // Outputs: Shapes count after adding rectangle: 2

        // User decides to undo the last change
        canvas.Restore(history.Undo());

        Console.WriteLine($"Shapes count after undo: {canvas.Shapes.Count}");
        // Outputs: Shapes count after undo: 1

        Console.ReadKey();
    }
}