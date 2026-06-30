using System;
namespace PrototypeDesignPattern
{
    /// <summary>
    /// Scenario: A large enterprise application might have various components or modules, each requiring different configurations. 
    ///     However, many modules have very similar configurations or share a common base. 
    ///     Instead of manually creating configurations for each module, administrators can duplicate (clone) a standard configuration template and then modify it as necessary.
    /// 
    /// Objective: Efficiently create module-specific configurations by cloning a standard template and adjusting the required settings.
    /// </summary>
    /// 
    //Prototype - IConfigurationPrototype Interface
    public interface IConfigurationPrototype
    {
        IConfigurationPrototype Clone();
    }

    //Concrete Prototype - Configuration Class
    public class Configuration : IConfigurationPrototype
    {
        public string DatabaseConnectionString { get; set; }
        public int Timeout { get; set; }
        public bool EnableLogging { get; set; }
        public string ModuleName { get; set; }

        public IConfigurationPrototype Clone()
        {
            return new Configuration
            {
                DatabaseConnectionString = this.DatabaseConnectionString,
                Timeout = this.Timeout,
                EnableLogging = this.EnableLogging,
                // ModuleName can be set separately after cloning
                ModuleName = string.Empty
            };
        }

        public void Display()
        {
            Console.WriteLine($"Configuration for {ModuleName}:");
            Console.WriteLine($"DB Connection: {DatabaseConnectionString} | Timeout: {Timeout}s | Logging: {EnableLogging}\n");
        }
    }
    
    //Client Code
    //Testing the Prototype Design Pattern
    public class Program9
    {
        public static void Main1()
        {
            // Base configuration template prepared by the IT team
            Configuration baseConfig = new Configuration
            {
                DatabaseConnectionString = "Server=myServer;Database=myDB;User Id=myUser;Password=myPass;",
                Timeout = 30,
                EnableLogging = true,
                ModuleName = "Base Configuration"
            };

            Console.WriteLine("Base Configuration:");
            baseConfig.Display();

            // Now, for a specific module called "PaymentProcessing", we want a similar configuration but with a longer timeout
            Configuration paymentConfig = (Configuration)baseConfig.Clone();
            paymentConfig.Timeout = 60;
            paymentConfig.ModuleName = "PaymentProcessing";

            Console.WriteLine("Payment Processing Module Configuration:");
            paymentConfig.Display();

            Console.ReadKey();
        }
    }
}