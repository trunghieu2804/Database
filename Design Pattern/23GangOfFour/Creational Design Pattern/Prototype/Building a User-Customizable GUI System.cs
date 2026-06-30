using System;
namespace PrototypeDesignPattern
{
    /// <summary>
    /// Imagine you’re building a user-customizable GUI system. 
    /// Users can create various styled buttons with intricate designs, and they want to reuse them to create similarly styled buttons but with different labels. 
    /// Users should be able to clone a styled button and then change its label without affecting the original button.
    /// </summary>
    /// 
    //Prototype - IButtonPrototype Interface
    public interface IButtonPrototype
    {
        IButtonPrototype Clone();
    }

    //Concrete Prototype - StyledButton Class
    public class StyledButton : IButtonPrototype
    {
        public string Label { get; set; }
        public string Color { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }

        public IButtonPrototype Clone()
        {
            return new StyledButton
            {
                // Copy the style attributes
                Color = this.Color,
                Width = this.Width,
                Height = this.Height,
                // New label can be set by the user
                Label = ""
            };
        }

        public void Display()
        {
            Console.WriteLine($"Button: {Label} | Color: {Color} | Size: {Width}x{Height}");
        }
    }
    
    //Client Code
    //Testing the Prototype Design Pattern
    public class Program5
    {
        public static void Main1()
        {
            // User creates a styled button
            StyledButton originalButton = new StyledButton
            {
                Label = "Submit",
                Color = "Blue",
                Width = 100,
                Height = 50
            };

            Console.WriteLine("Original Button:");
            originalButton.Display();

            // User wants a new button with the same style but a different label
            StyledButton clonedButton = (StyledButton)originalButton.Clone();
            clonedButton.Label = "Cancel";

            Console.WriteLine("Cloned Button:");
            clonedButton.Display();

            Console.ReadKey();
        }
    }
}