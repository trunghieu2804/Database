using System;
using System.Collections.Concurrent;

namespace SingletonDesignPattern12
{
    /// <summary>
    /// Let’s think of an application where we’d like to maintain various counters that track specific metrics or operations. 
    /// These counters might track the number of user logins, the number of files uploaded, API requests made, etc. 
    /// The Singleton pattern can ensure consistent tracking and access to these counters throughout the application.
    /// 
    /// Such a counter manager can be invaluable in large-scale applications where tracking operations or user interactions can provide insights into user behavior, application performance, and potential areas of optimization.
    /// </summary>
    public class AppCounterManager
    {
        // Static instance for Singleton
        private static readonly Lazy<AppCounterManager> _instance = new Lazy<AppCounterManager>(() => new AppCounterManager());

        // ConcurrentDictionary to hold counters; ensures thread-safety
        private ConcurrentDictionary<string, long> counters;

        // Private constructor to prevent external instantiation
        private AppCounterManager()
        {
            counters = new ConcurrentDictionary<string, long>();
        }

        // Public method to increment a specific counter
        public void IncrementCounter(string counterName)
        {
            counters.AddOrUpdate(counterName, 1, (key, currentValue) => currentValue + 1);
        }

        // Public method to get the value of a specific counter
        public long GetCounterValue(string counterName)
        {
            return counters.TryGetValue(counterName, out var value) ? value : 0;
        }

        // Public property to access the Singleton instance
        public static AppCounterManager Instance => _instance.Value;
    }
    
    //Client Code
    //Testing the Singleton Design Pattern
    public class Program
    {
        public static void Main1()
        {
            // Usage:
            // Increment the "UserLogins" counter
            AppCounterManager.Instance.IncrementCounter("UserLogins");

            // Retrieve the current value of the "UserLogins" counter
            long currentLogins = AppCounterManager.Instance.GetCounterValue("UserLogins");

            Console.ReadKey();
        }
    }
}