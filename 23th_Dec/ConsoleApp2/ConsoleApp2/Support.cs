using System;
using System.Collections.Generic;

public class SupportTicket
{
    public int TicketId { get; set; }
    public string Description { get; set; }
    public int Priority { get; set; }
    public string Status { get; set; }

    public SupportTicket(int ticketId, string description, int priority, string status)
    {
        TicketId = ticketId;
        Description = description;
        Priority = priority;
        Status = status;
    }
}

public class Program
{
    public static string ClassifyPriority(int priority) => priority switch
    {
        1 => "Critical",
        2 => "High",
        3 => "Medium",
        4 => "Low",
        _ => "Invalid"
    };

    public static void EvaluateTicket(SupportTicket ticket)
    {
        if (ticket is null)
        {
            Console.WriteLine("Missing ticket: No ticket data found.");
            return;
        }

        string classification = ClassifyPriority(ticket.Priority);
        Console.WriteLine($"Ticket {ticket.TicketId}: {ticket.Description} | Priority: {classification} | Status: {ticket.Status}");

        if (ticket is { Priority: 1, Status: "Open" })
        {
            Console.WriteLine($"  -> Immediate Action Required for Ticket {ticket.TicketId}");
        }
    }

    public static void Main()
    {
        List<SupportTicket> tickets = new List<SupportTicket>
        {
            new SupportTicket(101, "Database server down", 1, "Open"),
            new SupportTicket(102, "Payment gateway timeout", 2, "In Progress"),
            new SupportTicket(103, "UI alignment glitch", 3, "Open"),
            new SupportTicket(104, "Update FAQ section", 4, "Closed"),
            new SupportTicket(105, "Unknown system warning", 9, "Open"),
            null
        };

        foreach (var ticket in tickets)
        {
            EvaluateTicket(ticket);
        }
    }
}