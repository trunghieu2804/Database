using System;
namespace SingletonDesignPattern6
{
    /// <summary>
    /// In some applications, especially desktop-based ones, tracking the user’s session information (like usernames, roles, or preferences) across various application parts can be critical. 
    /// Using the Singleton pattern ensures that the user’s session is managed consistently.
    /// 
    /// For web applications, sessions are typically managed differently due to HTTP’s stateless nature and multiple clients’ presence.
    /// </summary>
    /// 
    public class UserSession
    {
        // Static instance for Singleton
        private static readonly UserSession _instance = new UserSession();

        // Properties to represent session data
        public string Username { get; private set; }
        public string[] Roles { get; private set; }
        // ... Other session-related properties ...

        // Private constructor to prevent external instantiation
        private UserSession() { }

        // Public method to initialize session
        public void Initialize(string username, string[] roles)
        {
            Username = username;
            Roles = roles;
            // ... Initialization of other properties ...
        }

        // Public method to clear session (e.g., on logout)
        public void Clear()
        {
            Username = null;
            Roles = null;
            // ... Clear other properties ...
        }

        // Public property to access the Singleton instance
        public static UserSession Instance => _instance;
    }
    
    //Client Code
    //Testing the Singleton Design Pattern
    public class Program
    {
        public static void Main1()
        {
            // Initialize the session after a user logs in
            UserSession.Instance.Initialize("JohnDoe", new[] { "Admin", "User" });

            // Access session information from anywhere in the app
            string currentUser = UserSession.Instance.Username;

            // Clear the session when a user logs out
            UserSession.Instance.Clear();

            Console.ReadKey();
        }
    }
}