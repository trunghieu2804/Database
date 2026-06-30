using System;
namespace AbstractFactoryDesignPattern5
{
    // Abstract Products
    public interface IButton
    {
        void Render();
    }

    public interface IMenu
    {
        void Display();
    }

    // Concrete Products for Mobile
    public class MobileButton : IButton
    {
        public void Render()
        {
            Console.WriteLine("Rendering a mobile button.");
        }
    }

    public class MobileMenu : IMenu
    {
        public void Display()
        {
            Console.WriteLine("Displaying a mobile menu.");
        }
    }

    // Concrete Products for Desktop
    public class DesktopButton : IButton
    {
        public void Render()
        {
            Console.WriteLine("Rendering a desktop button.");
        }
    }

    public class DesktopMenu : IMenu
    {
        public void Display()
        {
            Console.WriteLine("Displaying a desktop menu.");
        }
    }

    // Abstract Factory
    public interface IUIFactory
    {
        IButton CreateButton();
        IMenu CreateMenu();
    }

    // Concrete Factories
    public class MobileUIFactory : IUIFactory
    {
        public IButton CreateButton() => new MobileButton();
        public IMenu CreateMenu() => new MobileMenu();
    }

    public class DesktopUIFactory : IUIFactory
    {
        public IButton CreateButton() => new DesktopButton();
        public IMenu CreateMenu() => new DesktopMenu();
    }

    // Client Code
    public class UserInterface
    {
        private readonly IButton _button;
        private readonly IMenu _menu;

        public UserInterface(IUIFactory factory)
        {
            _button = factory.CreateButton();
            _menu = factory.CreateMenu();
        }

        public void RenderUI()
        {
            _button.Render();
            _menu.Display();
        }
    }
    
    // Testing the Abstract Factory Design Pattern
    public class Program7
    {
        public static void Main1()
        {
            Console.WriteLine("Creating UI for Mobile:");
            var mobileFactory = new MobileUIFactory();
            var mobileUI = new UserInterface(mobileFactory);
            mobileUI.RenderUI();

            Console.WriteLine("\nCreating UI for Desktop:");
            var desktopFactory = new DesktopUIFactory();
            var desktopUI = new UserInterface(desktopFactory);
            desktopUI.RenderUI();

            Console.ReadKey();
        }
    }
}