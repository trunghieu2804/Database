using System;
namespace FactoryDesignPattern
{
    //Define the Product Interface
    public interface ITheme
    {
        string BackgroundColor { get; }
        string TextColor { get; }
        void ApplyTheme();
    }

    //Concrete Implementations for the Products
    public class DarkMode : ITheme
    {
        public string BackgroundColor => "#000000";
        public string TextColor => "#FFFFFF";

        public void ApplyTheme()
        {
            Console.WriteLine("Applying Dark Mode...");
            // Logic for applying dark theme elements
        }
    }

    public class LightMode : ITheme
    {
        public string BackgroundColor => "#FFFFFF";
        public string TextColor => "#000000";

        public void ApplyTheme()
        {
            Console.WriteLine("Applying Light Mode...");
            // Logic for applying light theme elements
        }
    }

    public class BlueMode : ITheme
    {
        public string BackgroundColor => "#0000FF";
        public string TextColor => "#FFFFFF";

        public void ApplyTheme()
        {
            Console.WriteLine("Applying Blue Mode...");
            // Logic for applying blue theme elements
        }
    }

    //Factory Class to Produce the Products
    public static class ThemeFactory
    {
        public static ITheme CreateTheme(string themeName)
        {
            switch (themeName.ToLower())
            {
                case "dark":
                    return new DarkMode();
                case "light":
                    return new LightMode();
                case "blue":
                    return new BlueMode();
                default:
                    throw new ArgumentException("Invalid theme specified");
            }
        }
    }
    
    // Testing the Factory Design Pattern
    public class Program10
    {
        public static void Main1()
        {
            Console.WriteLine("Select the UI theme (Dark, Light, Blue): ");
            string themeName = Console.ReadLine();

            try
            {
                ITheme theme = ThemeFactory.CreateTheme(themeName);
                theme.ApplyTheme();   // Applying the selected UI theme
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.ReadKey();
        }
    }
}