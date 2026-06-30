using System;
using System.Data.SqlClient;

namespace SingletonDesignPattern2
{
    /// <summary>
    /// Creating a new connection every time data needs to be accessed can be time-consuming and resource-intensive. 
    /// Reusing a connection or managing a pool of connections can be more efficient. 
    /// The Singleton pattern can be used to manage this shared connection or pool.
    /// </summary>
    public class DatabaseConnectionManager
    {
        // Static variable to hold the single instance of the class
        private static readonly DatabaseConnectionManager _instance = new DatabaseConnectionManager();

        // SqlConnection object
        private SqlConnection _connection;

        // Private constructor to prevent external instantiation
        private DatabaseConnectionManager()
        {
            // Initialize the SqlConnection object here. For simplicity, connection string is hardcoded.
            _connection = new SqlConnection("YourConnectionStringHere");
        }

        // Public property to access the single instance
        public static DatabaseConnectionManager Instance
        {
            get
            {
                return _instance;
            }
        }

        // Method to open the connection
        public void OpenConnection()
        {
            if (_connection.State == System.Data.ConnectionState.Closed)
            {
                _connection.Open();
            }
        }

        // Method to close the connection
        public void CloseConnection()
        {
            if (_connection.State == System.Data.ConnectionState.Open)
            {
                _connection.Close();
            }
        }

        // Method to get the SqlConnection object for executing commands
        public SqlConnection GetConnection()
        {
            return _connection;
        }
    }

    //Client Code
    //Testing the Singleton Design Pattern
    public class Program
    {
        public static void Main()
        {
            DatabaseConnectionManager.Instance.OpenConnection();
            SqlCommand command = new SqlCommand("Your SQL Query Here", DatabaseConnectionManager.Instance.GetConnection());
            // ... Execute command ...
            DatabaseConnectionManager.Instance.CloseConnection();

            Console.ReadKey();
        }
    }
}