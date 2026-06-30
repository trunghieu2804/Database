using System;
using System.Collections.Generic;
namespace SingletonDesignPattern10
{
    /// <summary>
    /// A Service Locator is a design pattern used to locate services used by applications. 
    /// This pattern is particularly useful for decoupling application components, as it allows a component to retrieve a service without knowing its concrete type, only its interface. 
    /// A Singleton implementation ensures that the service registrations and resolutions are consistent across the application.
    /// </summary>
    /// 
    public class ServiceLocator
    {
        // Static instance for Singleton
        private static readonly ServiceLocator _instance = new ServiceLocator();

        // Dictionary to hold services
        private Dictionary<Type, object> services;

        // Private constructor to prevent external instantiation
        private ServiceLocator()
        {
            services = new Dictionary<Type, object>();
        }

        // Public method to register a service
        public void RegisterService<T>(T service)
        {
            Type type = typeof(T);
            if (!services.ContainsKey(type))
            {
                services[type] = service;
            }
            else
            {
                throw new ArgumentException($"Service of type {type.FullName} is already registered.");
            }
        }

        // Public method to get a service
        public T GetService<T>()
        {
            Type type = typeof(T);
            if (services.TryGetValue(type, out var service))
            {
                return (T)service;
            }
            else
            {
                throw new InvalidOperationException($"Service of type {type.FullName} is not registered.");
            }
        }

        // Public property to access the Singleton instance
        public static ServiceLocator Instance => _instance;
    }
    
    // Define some service and interface
    public interface ILogger
    {
        void Log(string message);
    }

    public class ConsoleLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine(message);
        }
    }
    
    //Client Code
    //Testing the Singleton Design Pattern
    public class Program
    {
        public static void Main1()
        {
            // Registering and using the service
            ServiceLocator.Instance.RegisterService<ILogger>(new ConsoleLogger());
            var logger = ServiceLocator.Instance.GetService<ILogger>();
            logger.Log("This is a test message.");

            Console.ReadKey();
        }
    }
}