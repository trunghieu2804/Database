using System;
using System.Collections.Generic;

namespace MementoDesignPattern5;

/// <summary>
/// Let’s consider an application that provides a drawing board where a user can make various drawings, and the application provides undo functionality to undo the user’s last action. 
/// You are developing a drawing application. 
/// The user can draw various shapes on the board. 
/// After each draw, the current state of the drawing board is saved. 
/// If the user doesn’t like the latest drawing or makes a mistake, they can undo their last action.
/// </summary>

//DrawingMemento - Captures a snapshot of the drawing board.
public class DrawingMemento
{
    public List<string> Shapes { get; }

    public DrawingMemento(List<string> shapes)
    {
        // Create a deep copy of shapes to store in the memento
        this.Shapes = new List<string>(shapes);
    }
}

//DrawingBoard - Represents our drawing board.
public class DrawingBoard
{
    public List<string> Shapes { get; } = new List<string>();

    public void Draw(string shape)
    {
        Shapes.Add(shape);
    }

    public DrawingMemento SaveState()
    {
        return new DrawingMemento(Shapes);
    }

    public void RestoreState(DrawingMemento memento)
    {
        Shapes.Clear();
        Shapes.AddRange(memento.Shapes);
    }
}

//History - Maintains a list of saved drawing board states.
public class DrawingHistory
{
    private Stack<DrawingMemento> _history = new Stack<DrawingMemento>();

    public void Save(DrawingBoard board)
    {
        _history.Push(board.SaveState());
    }

    public DrawingMemento Undo()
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
        DrawingBoard board = new DrawingBoard();
        DrawingHistory history = new DrawingHistory();

        board.Draw("Circle");
        board.Draw("Square");
        history.Save(board); // Save current state

        board.Draw("Triangle");
        history.Save(board); // Save current state

        board.Draw("Rectangle");

        Console.WriteLine(string.Join(", ", board.Shapes));
        // Outputs: Circle, Square, Triangle, Rectangle

        // Undo the last action
        board.RestoreState(history.Undo());

        Console.WriteLine(string.Join(", ", board.Shapes));
        // Outputs: Circle, Square, Triangle

        Console.ReadKey();
    }
}