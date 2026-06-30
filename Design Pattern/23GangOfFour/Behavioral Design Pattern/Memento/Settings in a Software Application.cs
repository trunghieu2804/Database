using System;
using System.Collections.Generic;

namespace MementoDesignPattern2;

/// <summary>
/// Consider a real-time example of dealing with user settings in a software application. 
/// Users can modify their settings and preview them. 
/// If they don’t like the changes, they’d want to restore the previous settings.
/// </summary>

//SettingsMemento - This stores a snapshot of user settings.
public class SettingsMemento
{
    public string ThemeColor { get; }
    public string FontSize { get; }
    public string Layout { get; }

    public SettingsMemento(string themeColor, string fontSize, string layout)
    {
        ThemeColor = themeColor;
        FontSize = fontSize;
        Layout = layout;
    }
}

//UserSettings - This is the actual settings object which users modify.
public class UserSettings
{
    public string ThemeColor { get; set; }
    public string FontSize { get; set; }
    public string Layout { get; set; }

    public SettingsMemento CreateSnapshot()
    {
        return new SettingsMemento(ThemeColor, FontSize, Layout);
    }

    public void RestoreFromSnapshot(SettingsMemento snapshot)
    {
        ThemeColor = snapshot.ThemeColor;
        FontSize = snapshot.FontSize;
        Layout = snapshot.Layout;
    }
}

//SettingsHistory - This maintains a history of user settings.
public class SettingsHistory
{
    private Stack<SettingsMemento> _history = new Stack<SettingsMemento>();

    public void SaveSnapshot(SettingsMemento memento)
    {
        _history.Push(memento);
    }

    public SettingsMemento GetLastSnapshot()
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
        UserSettings settings = new UserSettings();
        SettingsHistory history = new SettingsHistory();

        // Set initial settings
        settings.ThemeColor = "Blue";
        settings.FontSize = "Medium";
        settings.Layout = "Grid";

        // Save initial state
        history.SaveSnapshot(settings.CreateSnapshot());

        // User modifies settings to see how they look
        settings.ThemeColor = "Dark Mode";
        settings.Layout = "List";

        // User doesn't like the Dark Mode. Wants to revert.
        settings.RestoreFromSnapshot(history.GetLastSnapshot());

        Console.WriteLine($"Theme: {settings.ThemeColor}, Layout: {settings.Layout}");
        // Outputs: Theme: Blue, Layout: Grid

        Console.ReadKey();
    }
}