using System;
using System.Collections.Generic;

namespace SingletonDesignPattern11
{
    /// <summary>
    /// Let’s consider the scenario of an In-Memory Cache in an application. 
    ///     An in-memory cache helps improve performance by storing frequently used data in memory so that future requests for the same data can be served faster without fetching it from a slower data source (e.g., a database or an external API).
    /// 
    /// A Singleton pattern ensures that all application parts use the same cache instance, maintaining data consistency.
    /// </summary>
    public class InMemoryCache
    {
        // Static instance for Singleton
        private static readonly Lazy<InMemoryCache> _instance = new Lazy<InMemoryCache>(() => new InMemoryCache());

        // Dictionary to hold cached data
        private Dictionary<string, object> cacheStore;

        // Private constructor to prevent external instantiation
        private InMemoryCache()
        {
            cacheStore = new Dictionary<string, object>();
        }

        // Public method to add or update an item in the cache
        public void AddOrUpdate(string key, object data)
        {
            if (cacheStore.ContainsKey(key))
            {
                cacheStore[key] = data;
            }
            else
            {
                cacheStore.Add(key, data);
            }
        }

        // Public method to retrieve an item from the cache
        public object Get(string key)
        {
            cacheStore.TryGetValue(key, out var data);
            return data;
        }

        // Public method to remove an item from the cache
        public void Remove(string key)
        {
            if (cacheStore.ContainsKey(key))
            {
                cacheStore.Remove(key);
            }
        }

        // Public property to access the Singleton instance
        public static InMemoryCache Instance => _instance.Value;
    }
    
    //Client Code
    //Testing the Singleton Design Pattern
    public class Program
    {
        public static void Main1()
        {
            // Usage:
            // Store data in the cache
            InMemoryCache.Instance.AddOrUpdate("UserData", "someUserDataObject");

            // Retrieve data from the cache
            var cachedData = InMemoryCache.Instance.Get("UserData");

            // Remove data from the cache
            InMemoryCache.Instance.Remove("UserData");
            Console.ReadKey();
        }
    }
}