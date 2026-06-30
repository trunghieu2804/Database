using System;
using System.Collections.Generic;
using System.Linq;

namespace CommandDesignPattern4;

/// <summary>
/// In this graphics editor, users can draw circles and rectangles. 
/// Each drawing action is a command. 
/// The editor should also be able to undo and redo these drawing actions.
/// </summary>

//Command Interface
public interface ICommand
{
    void Execute();
    void Undo();
}

//Receiver - Graphics Editor Canvas
public class Canvas
{
    public void DrawCircle()
    {
        Console.WriteLine("Circle drawn");
    }

    public void RemoveCircle()
    {
        Console.WriteLine("Circle removed");
    }

    public void DrawRectangle()
    {
        Console.WriteLine("Rectangle drawn");
    }

    public void RemoveRectangle()
    {
        Console.WriteLine("Rectangle removed");
    }
}

//Concrete Commands
public class DrawCircleCommand : ICommand
{
    private Canvas _canvas;

    public DrawCircleCommand(Canvas canvas)
    {
        _canvas = canvas;
    }

    public void Execute()
    {
        _canvas.DrawCircle();
    }

    public void Undo()
    {
        _canvas.RemoveCircle();
    }
}

public class DrawRectangleCommand : ICommand
{
    private Canvas _canvas;

    public DrawRectangleCommand(Canvas canvas)
    {
        _canvas = canvas;
    }

    public void Execute()
    {
        _canvas.DrawRectangle();
    }

    public void Undo()
    {
        _canvas.RemoveRectangle();
    }
}

//Invoker - Graphics Editor
public class GraphicsEditor
{
    private Stack<ICommand> _commandHistory = new Stack<ICommand>();

    public void ExecuteCommand(ICommand command)
    {
        command.Execute();
        _commandHistory.Push(command);
    }

    public void UndoLastCommand()
    {
        if (_commandHistory.Any())
        {
            var lastCommand = _commandHistory.Pop();
            lastCommand.Undo();
        }
    }
}

// Testing the Command Design Pattern
// Client Code
public class Program
{
    public static void Main1()
    {
        Canvas canvas = new Canvas();
        GraphicsEditor editor = new GraphicsEditor();

        ICommand drawCircle = new DrawCircleCommand(canvas);
        ICommand drawRectangle = new DrawRectangleCommand(canvas);

        editor.ExecuteCommand(drawCircle);
        editor.ExecuteCommand(drawRectangle);

        // Undo last action (Remove rectangle)
        editor.UndoLastCommand();

        // Undo previous action (Remove circle)
        editor.UndoLastCommand();

        Console.ReadKey();
    }
}