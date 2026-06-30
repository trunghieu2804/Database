using System;
using System.Collections.Generic;


namespace PrototypeDesignPattern
{
    //Prototype - ISchedulePrototype Interface
    public interface ISchedulePrototype
    {
        ISchedulePrototype Clone();
    }

    //Concrete Prototype - ConferenceSchedule Class
    public class ConferenceSchedule : ISchedulePrototype
    {
        public List<string> Sessions { get; set; } = new List<string>();
        public List<string> Speakers { get; set; } = new List<string>();

        public ISchedulePrototype Clone()
        {
            // Deep copying is important here since Lists are reference types.
            return new ConferenceSchedule
            {
                Sessions = new List<string>(this.Sessions),
                Speakers = new List<string>(this.Speakers)
            };
        }

        public void DisplaySchedule()
        {
            Console.WriteLine("Conference Schedule:");
            for (int i = 0; i < Sessions.Count; i++)
            {
                Console.WriteLine($"Session {i + 1}: {Sessions[i]} by {Speakers[i]}");
            }
            Console.WriteLine();
        }
    }
    
    //Client Code
    //Testing the Prototype Design Pattern
    public class Program
    {
        public static void Main1()
        {
            // Standard conference schedule template
            ConferenceSchedule standardSchedule = new ConferenceSchedule
            {
                Sessions = { "Welcome Note", "Tech Trends", "Networking Session" },
                Speakers = { "Host", "Tech Guru", "All Participants" }
            };

            Console.WriteLine("Standard Schedule:");
            standardSchedule.DisplaySchedule();

            // A client wants a similar schedule but with an added "Innovation Talk".
            ConferenceSchedule customSchedule = (ConferenceSchedule)standardSchedule.Clone();
            customSchedule.Sessions.Insert(2, "Innovation Talk");
            customSchedule.Speakers.Insert(2, "Innovation Expert");

            Console.WriteLine("Custom Schedule for Client A:");
            customSchedule.DisplaySchedule();

            Console.ReadKey();
        }
    }
}