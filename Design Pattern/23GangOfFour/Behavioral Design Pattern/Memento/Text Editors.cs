using System;
using System.Collections.Generic;

namespace MementoDesignPattern6;

/// <summary>
/// Imagine a simple text editor (like Notepad). 
/// Users can create a snapshot at various intervals as they type text. 
/// If they make an error or want to go back to a previous version of the document, they can restore from one of the saved snapshots.
/// </summary>

//EditorMemento - Captures a snapshot of the editor's content.
public class EditorMemento
{
    public string Content { get; }

    public EditorMemento(string content)
    {
        this.Content = content;
    }
}

//TextEditor - Represents our editor.
public class TextEditor
{
    public string Content { get; set; }

    public EditorMemento SaveState()
    {
        return new EditorMemento(Content);
    }

    public void RestoreState(EditorMemento memento)
    {
        Content = memento.Content;
    }
}

//EditorHistory - Maintains a list of saved editor states.
public class EditorHistory
{
    private Stack<EditorMemento> _history = new Stack<EditorMemento>();

    public void Save(TextEditor editor)
    {
        _history.Push(editor.SaveState());
    }

    public EditorMemento Undo()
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
        TextEditor editor = new TextEditor();
        EditorHistory history = new EditorHistory();

        editor.Content = "Hello, World!";
        history.Save(editor);  // Save current state

        editor.Content = "Hello, Memento!";
        history.Save(editor);  // Save current state

        editor.Content = "Hello, Design Patterns!";

        Console.WriteLine(editor.Content);
        // Outputs: Hello, Design Patterns!

        // Undo to the last saved state
        editor.RestoreState(history.Undo());

        Console.WriteLine(editor.Content);
        // Outputs: Hello, Memento!

        // Undo to the previous saved state
        editor.RestoreState(history.Undo());

        Console.WriteLine(editor.Content);
        // Outputs: Hello, World!

        Console.ReadKey();
    }
}