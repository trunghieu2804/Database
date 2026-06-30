using System;
namespace ChainOfResponsibilityDesignPattern3;

/// <summary>
/// Let’s imagine a scenario where a user submits a support ticket. The ticket might be a simple question, a technical problem, or a high-priority complaint. The system should be able to route these tickets based on their complexity and urgency:
//  - Simple Queries: Handled by Junior Support Representatives.
//  - Technical Issues: Handled by Senior Support Engineers.
//  - High-priority Complaints: Escalated to the Support Manager.
/// </summary>


//TicketType Enum
public enum TicketType
{
    SimpleQuery,
    TechnicalIssue,
    HighPriorityComplaint
}

//SupportTicket Object
public class SupportTicket
{
    public TicketType Type { get; set; }
    public string Description { get; set; }

    public SupportTicket(TicketType type, string description)
    {
        Type = type;
        Description = description;
    }
}

//Abstract Handler
public abstract class SupportHandler
{
    protected SupportHandler nextHandler;

    public void SetNextHandler(SupportHandler handler)
    {
        nextHandler = handler;
    }

    public abstract void HandleTicket(SupportTicket ticket);
}

//Concrete Handlers
public class JuniorSupport : SupportHandler
{
    public override void HandleTicket(SupportTicket ticket)
    {
        if (ticket.Type == TicketType.SimpleQuery)
        {
            Console.WriteLine("Junior Support Handled: " + ticket.Description);
        }
        else if (nextHandler != null)
        {
            nextHandler.HandleTicket(ticket);
        }
    }
}

public class SeniorEngineer : SupportHandler
{
    public override void HandleTicket(SupportTicket ticket)
    {
        if (ticket.Type == TicketType.TechnicalIssue)
        {
            Console.WriteLine("Senior Engineer Handled: " + ticket.Description);
        }
        else if (nextHandler != null)
        {
            nextHandler.HandleTicket(ticket);
        }
    }
}

public class SupportManager : SupportHandler
{
    public override void HandleTicket(SupportTicket ticket)
    {
        if (ticket.Type == TicketType.HighPriorityComplaint)
        {
            Console.WriteLine("Support Manager Escalated and Handled: " + ticket.Description);
        }
        else
        {
            Console.WriteLine($"Ticket Not Handled: {ticket.Description}. Escalate Further or Allocate Resources!");
        }
    }
}

//Client Code
public class Program
{
    static void Main1()
    {
        // Setup support chain
        var juniorSupport = new JuniorSupport();
        var seniorEngineer = new SeniorEngineer();
        var supportManager = new SupportManager();

        juniorSupport.SetNextHandler(seniorEngineer);
        seniorEngineer.SetNextHandler(supportManager);

        // Create tickets
        var ticket1 = new SupportTicket(TicketType.SimpleQuery, "How do I Reset my Password?");
        var ticket2 = new SupportTicket(TicketType.TechnicalIssue, "App Crashes when I Press Start Button.");
        var ticket3 = new SupportTicket(TicketType.HighPriorityComplaint, "Data Breach Detected!");

        // Process tickets
        juniorSupport.HandleTicket(ticket1);
        juniorSupport.HandleTicket(ticket2);
        juniorSupport.HandleTicket(ticket3);

        Console.ReadLine();
    }
}