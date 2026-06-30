using System;
using System.Collections.Generic;
using System.Linq;
namespace BuilderDesignPattern
{
    //Product: ServerConfiguration
    public class ServerConfiguration
    {
        public string OperatingSystem { get; set; }
        public string ServerType { get; set; }  // e.g., Web, Database, Cache
        public string Database { get; set; }    // Optional: Database software
        public List<string> Middleware { get; set; } = new List<string>();
        public bool HasFirewall { get; set; }

        public void DisplayConfig()
        {
            Console.WriteLine($"OS: {OperatingSystem}");
            Console.WriteLine($"Server Type: {ServerType}");
            Console.WriteLine($"Database: {Database ?? "None"}");
            Console.WriteLine($"Middleware: {string.Join(", ", Middleware)}");
            Console.WriteLine($"Firewall: {(HasFirewall ? "Enabled" : "Disabled")}");
        }
    }

    //Builder (Abstract Builder)
    public abstract class ServerBuilder
    {
        protected ServerConfiguration Configuration { get; private set; } = new ServerConfiguration();

        public abstract void SetOperatingSystem();
        public abstract void SetServerType();
        public abstract void InstallDatabase();
        public abstract void InstallMiddleware();
        public abstract void EnableFirewall();

        public ServerConfiguration GetConfiguration() => Configuration;
    }

    //Concrete Builder: WebServerBuilder
    public class WebServerBuilder : ServerBuilder
    {
        public override void SetOperatingSystem()
        {
            Configuration.OperatingSystem = "Linux";
        }

        public override void SetServerType()
        {
            Configuration.ServerType = "Web";
        }

        public override void InstallDatabase()
        {
            // For this web server, no DB installation
        }

        public override void InstallMiddleware()
        {
            Configuration.Middleware.Add("Nginx");
            Configuration.Middleware.Add("Node.js");
        }

        public override void EnableFirewall()
        {
            Configuration.HasFirewall = true;
        }
    }

    //Director: ServerDeployment
    public class ServerDeployment
    {
        public void Deploy(ServerBuilder builder)
        {
            builder.SetOperatingSystem();
            builder.SetServerType();
            builder.InstallDatabase();
            builder.InstallMiddleware();
            builder.EnableFirewall();
        }
    }
    
    //Client Code
    //Testing the Builder Design Pattern
    public class Program3
    {
        public static void Main1()
        {
            var deployer = new ServerDeployment();
            var webServerBuilder = new WebServerBuilder();

            deployer.Deploy(webServerBuilder);

            var serverConfig = webServerBuilder.GetConfiguration();
            serverConfig.DisplayConfig();

            Console.ReadKey();
        }
    }
}