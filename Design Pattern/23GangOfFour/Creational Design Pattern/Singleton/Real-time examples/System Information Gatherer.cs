using System;
namespace SingletonDesignPattern7
{
    /// <summary>
    /// Suppose you have a utility in your application that gathers and provides information about the system it’s running on—details like OS version, available RAM, CPU type, etc. 
    /// Such information typically remains constant during the application’s lifecycle.
    /// 
    /// This utility provides a clear mechanism to gather and use system information across an application, ensuring performance and consistency.
    /// </summary>
    /// 
    public class SystemInfoGatherer
    {
        // Static instance for Singleton
        private static readonly SystemInfoGatherer _instance = new SystemInfoGatherer();

        // Properties representing system information
        public string OSVersion { get; }
        public string MachineName { get; }
        public int ProcessorCount { get; }
        // ... Other system-related properties ...

        // Private constructor to prevent external instantiation and gather system info
        private SystemInfoGatherer()
        {
            OSVersion = Environment.OSVersion.ToString();
            MachineName = Environment.MachineName;
            ProcessorCount = Environment.ProcessorCount;
            // ... Gather other system information ...
        }

        // Public property to access the Singleton instance
        public static SystemInfoGatherer Instance => _instance;
    }
    
    //Client Code
    //Testing the Singleton Design Pattern
    public class Program
    {
        public static void Main1()
        {
            // Access system information from any part of the application
            string os = SystemInfoGatherer.Instance.OSVersion;

            Console.ReadKey();
        }
    }
}