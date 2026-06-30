using System;
using System.Collections.Generic;
using System.Text;

namespace CommandDesignPattern6;

/// <summary>
/// Let’s consider a text editor where users can write, delete, copy, and paste text. 
/// In the text editor, various actions can be executed on the text. 
/// These actions can include writing some text, deleting a specific range of text, copying, and pasting. 
/// Each of these actions can be encapsulated as a command.
/// </summary>

//Command Interface
public interface ITextCommand
{
    void Execute();
    void Undo();
}

//Receiver - TextDocument
public class TextDocument
{
    public StringBuilder Content { get; } = new StringBuilder();

    public void Write(string text)
    {
        Content.Append(text);
    }

    public void Delete(int startIndex, int length)
    {
        Content.Remove(startIndex, length);
    }

    // Other methods for copy and paste can be added if needed
}

//Concrete Commands
public class WriteCommand : ITextCommand
{
    private TextDocument _document;
    private string _text;

    public WriteCommand(TextDocument document, string text)
    {
        _document = document;
        _text = text;
    }

    public void Execute()
    {
        _document.Write(_text);
    }

    public void Undo()
    {
        _document.Delete(_document.Content.Length - _text.Length, _text.Length);
    }
}

public class DeleteCommand : ITextCommand
{
    private TextDocument _document;
    private string _deletedText;
    private int _startIndex;

    public DeleteCommand(TextDocument document, int startIndex, int length)
    {
        _document = document;
        _startIndex = startIndex;
        _deletedText = _document.Content.ToString().Substring(startIndex, length);
    }

    public void Execute()
    {
        _document.Delete(_startIndex, _deletedText.Length);
    }

    public void Undo()
    {
        _document.Content.Insert(_startIndex, _deletedText);
    }
}

//Invoker - TextEditor
public class TextEditor
{
    private Stack<ITextCommand> _commandHistory = new Stack<ITextCommand>();

    public void ExecuteCommand(ITextCommand command)
    {
        command.Execute();
        _commandHistory.Push(command);
    }

    public void UndoLastCommand()
    {
        if (_commandHistory.Count > 0)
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
        TextDocument document = new TextDocument();
        TextEditor editor = new TextEditor();

        editor.ExecuteCommand(new WriteCommand(document, "Hello, world!"));
        Console.WriteLine(document.Content); // Outputs: Hello, world!

        editor.ExecuteCommand(new DeleteCommand(document, 7, 5));
        Console.WriteLine(document.Content); // Outputs: Hello, !

        editor.UndoLastCommand();
        Console.WriteLine(document.Content); // Outputs: Hello, world!

        Console.ReadKey();
    }
}