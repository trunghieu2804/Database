using System;
namespace SingletonDesignPattern6
{
    /// <summary>
    /// Imagine a desktop application where users can customize the visual theme. 
    /// This theme may include colors, fonts, and other aesthetic elements. 
    /// A Singleton pattern can manage and provide consistent access to the current theme settings throughout the application.
    /// 
    /// Such a system provides a clear and efficient mechanism to manage and propagate theme changes throughout an application.
    /// </summary>
    public class ThemeManager
    {
        // Static instance for Singleton
        private static readonly ThemeManager _instance = new ThemeManager();

        // Properties representing theme settings
        public string BackgroundColor { get; private set; }
        public string FontColor { get; private set; }
        public string FontFamily { get; private set; }
        // ... Other theme-related properties ...

        // Private constructor to prevent external instantiation
        private ThemeManager()
        {
            // Default theme settings
            BackgroundColor = "White";
            FontColor = "Black";
            FontFamily = "Arial";
        }

        // Public method to update theme
        public void UpdateTheme(string backgroundColor, string fontColor, string fontFamily)
        {
            BackgroundColor = backgroundColor;
            FontColor = fontColor;
            FontFamily = fontFamily;
            // ... Update other properties ...

            // Optionally, notify other parts of the application about the theme change
            // using events, observers, etc.
        }

        // Public property to access the Singleton instance
        public static ThemeManager Instance => _instance;
    }
    
    //Client Code
    //Testing the Singleton Design Pattern
    public class Program
    {
        public static void Main1()
        {
            // Set a new theme
            ThemeManager.Instance.UpdateTheme("DarkGray", "White", "Calibri");

            // Access theme settings from anywhere in the app
            string currentFont = ThemeManager.Instance.FontFamily;

            Console.ReadKey();
        }
    }
}