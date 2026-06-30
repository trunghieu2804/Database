using System;
namespace SingletonDesignPattern1
{
    /// <summary>
    /// Service proxies are common constructs in distributed systems, acting as intermediaries between a client and a remote service, handling the intricacies of remote communication. 
    /// The Singleton pattern can ensure that a single proxy instance handles all communication with the remote service, providing efficiency and consistency.
    /// </summary>
    
    public interface IDataService
    {
        string GetData();
    }

    // Simulated remote service proxy
    public class DataServiceProxy : IDataService
    {
        // Static instance for Singleton
        private static readonly Lazy<DataServiceProxy> _instance =
            new Lazy<DataServiceProxy>(() => new DataServiceProxy());

        private DataServiceProxy()
        {
            // Initialization, perhaps establishing a connection to the remote service
        }

        public string GetData()
        {
            // Simulating a call to a remote service
            // In a real scenario, this would involve making an actual network request 
            // to retrieve the data.
            return "Data from remote service";
        }

        // Public property to access the Singleton instance
        public static DataServiceProxy Instance => _instance.Value;
    }
    
    //Client Code
    //Testing the Singleton Design Pattern
    public class Program
    {
        public static void Main()
        {
            // Usage:
            IDataService dataService = DataServiceProxy.Instance;
            string data = dataService.GetData();
            Console.WriteLine(data);

            Console.ReadKey();
        }
    }
}