using System;
namespace AbstractFactoryDesignPattern
{
    // Abstract Products
    public interface INotificationService
    {
        void Notify(string message);
    }

    public interface ISettings
    {
        string GetSetting(string key);
    }

    // Concrete Products for Android
    public class AndroidNotificationService : INotificationService
    {
        public void Notify(string message)
        {
            Console.WriteLine($"Android notification: {message}");
        }
    }

    public class AndroidSettings : ISettings
    {
        public string GetSetting(string key)
        {
            return $"Android setting value for {key}";
        }
    }

    // Concrete Products for iOS
    public class iOSNotificationService : INotificationService
    {
        public void Notify(string message)
        {
            Console.WriteLine($"iOS notification: {message}");
        }
    }

    public class iOSSettings : ISettings
    {
        public string GetSetting(string key)
        {
            return $"iOS setting value for {key}";
        }
    }

    // Abstract Factory
    public interface IPlatformFactory
    {
        INotificationService CreateNotificationService();
        ISettings CreateSettings();
    }

    // Concrete Factories
    public class AndroidFactory : IPlatformFactory
    {
        public INotificationService CreateNotificationService() => new AndroidNotificationService();
        public ISettings CreateSettings() => new AndroidSettings();
    }

    public class iOSFactory : IPlatformFactory
    {
        public INotificationService CreateNotificationService() => new iOSNotificationService();
        public ISettings CreateSettings() => new iOSSettings();
    }

    // Client Code
    public class ApplicationConfigurator
    {
        private readonly INotificationService _notificationService;
        private readonly ISettings _settings;

        public ApplicationConfigurator(IPlatformFactory factory)
        {
            _notificationService = factory.CreateNotificationService();
            _settings = factory.CreateSettings();
        }

        public void RunSampleOperations()
        {
            string usernameSetting = _settings.GetSetting("Username");
            Console.WriteLine($"Retrieved setting: {usernameSetting}");

            _notificationService.Notify("App started!");
        }
    }
    
    // Testing the Abstract Factory Design Pattern
    public class Program3
    {
        public static void Main1()
        {
            IPlatformFactory platformFactory;

            if (Environment.OSVersion.Platform == PlatformID.Unix) // A simplistic way to distinguish, not accurate for all scenarios
            {
                platformFactory = new iOSFactory();
            }
            else
            {
                platformFactory = new AndroidFactory();
            }

            var appConfigurator = new ApplicationConfigurator(platformFactory);
            appConfigurator.RunSampleOperations();

            Console.ReadKey();
        }
    }
}