using System.Collections.Generic;
using System.IO;
using System;
namespace SingletonDesignPattern4
{
    /// <summary>
    /// Many applications have configurations that need to be loaded from files, databases, or external services. 
    /// These configurations might include API keys, database connection strings, app settings, etc. 
    /// It’s beneficial to load these configurations once and provide a central access point throughout the application to ensure consistency and performance.
    /// </summary>

    public class AppConfig
    {
        // Static instance for Singleton
        private static readonly AppConfig _instance = new AppConfig();

        // Dictionary to hold configuration data
        private Dictionary<string, string> settings;

        // Private constructor to prevent external instantiation
        private AppConfig()
        {
            LoadConfiguration();
        }

        // Load configuration data from a file (or database, web service, etc.)
        private void LoadConfiguration()
        {
            string configFileContent = File.ReadAllText("appsettings.json");
            settings = JsonConvert.DeserializeObject<Dictionary<string, string>>(configFileContent);
        }

        // Public property to access the Singleton instance
        public static AppConfig Instance => _instance;

        // Get a specific setting by key
        public string GetSetting(string key)
        {
            settings.TryGetValue(key, out var value);
            return value;
        }
    }
    
    //Client Code
    //Testing the Singleton Design Pattern
    public class Program
    {
        public static void Main1()
        {
            string apiEndpoint = AppConfig.Instance.GetSetting("ApiEndpoint");

            Console.ReadKey();
        }
    }
}