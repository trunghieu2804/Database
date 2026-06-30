using System;
namespace AbstractFactoryDesignPattern
{
    // Abstract Products
    public interface ICommand
    {
        void Execute(string query);
    }

    public interface IConnection
    {
        void OpenConnection();
    }

    // Concrete Products for SQL Server
    public class SQLServerCommand : ICommand
    {
        public void Execute(string query)
        {
            Console.WriteLine($"SQL Server executing command: {query}");
        }
    }

    public class SQLServerConnection : IConnection
    {
        public void OpenConnection()
        {
            Console.WriteLine("SQL Server connection opened.");
        }
    }

    // Concrete Products for Oracle
    public class OracleCommand : ICommand
    {
        public void Execute(string query)
        {
            Console.WriteLine($"Oracle executing command: {query}");
        }
    }

    public class OracleConnection : IConnection
    {
        public void OpenConnection()
        {
            Console.WriteLine("Oracle connection opened.");
        }
    }

    // Abstract Factory
    public interface IDatabaseFactory
    {
        ICommand CreateCommand();
        IConnection CreateConnection();
    }

    // Concrete Factories
    public class SQLServerFactory : IDatabaseFactory
    {
        public ICommand CreateCommand() => new SQLServerCommand();
        public IConnection CreateConnection() => new SQLServerConnection();
    }

    public class OracleFactory : IDatabaseFactory
    {
        public ICommand CreateCommand() => new OracleCommand();
        public IConnection CreateConnection() => new OracleConnection();
    }

    // Client Code
    public class DatabaseManager
    {
        private readonly ICommand _command;
        private readonly IConnection _connection;

        public DatabaseManager(IDatabaseFactory factory)
        {
            _command = factory.CreateCommand();
            _connection = factory.CreateConnection();
        }

        public void PerformDatabaseOperations(string query)
        {
            _connection.OpenConnection();
            _command.Execute(query);
        }
    }
    
    // Testing the Abstract Factory Design Pattern
    public class Program6
    {
        public static void Main1()
        {
            Console.WriteLine("Using SQL Server:");
            var sqlFactory = new SQLServerFactory();
            var sqlManager = new DatabaseManager(sqlFactory);
            sqlManager.PerformDatabaseOperations("SELECT * FROM Users");

            Console.WriteLine("\nUsing Oracle:");
            var oracleFactory = new OracleFactory();
            var oracleManager = new DatabaseManager(oracleFactory);
            oracleManager.PerformDatabaseOperations("SELECT * FROM Employees");

            Console.ReadKey();
        }
    }
}