using System;
using System.Collections.Generic;
namespace SingletonDesignPattern8
{
    /// <summary>
    /// In many web and desktop applications, a centralized mechanism to manage notifications (like errors, system alerts, or user messages) can be valuable. 
    /// The Singleton pattern can ensure a unified way of handling these notifications across different components.
    /// 
    /// Such a manager offers a cohesive approach to handle alerts, messages, or other notifications throughout an application’s lifecycle.
    /// </summary>
    public class NotificationManager
    {
        // Static instance for Singleton
        private static readonly NotificationManager _instance = new NotificationManager();

        // List to hold notifications
        private List<string> notifications;

        // Private constructor to prevent external instantiation
        private NotificationManager()
        {
            notifications = new List<string>();
        }

        // Public method to add a notification
        public void AddNotification(string message)
        {
            notifications.Add(message);
            // Optionally, you could trigger an event or update a UI element here
        }

        // Public method to retrieve all notifications
        public IEnumerable<string> GetNotifications()
        {
            return notifications.AsReadOnly();
        }

        // Public method to clear notifications
        public void ClearNotifications()
        {
            notifications.Clear();
        }

        // Public property to access the Singleton instance
        public static NotificationManager Instance => _instance;
    }
    
    //Client Code
    //Testing the Singleton Design Pattern
    public class Program
    {
        public static void Main1()
        {
            // Add a notification
            NotificationManager.Instance.AddNotification("Low disk space!");

            // Fetch notifications to display or process
            var currentNotifications = NotificationManager.Instance.GetNotifications();

            Console.ReadKey();
        }
    }
}