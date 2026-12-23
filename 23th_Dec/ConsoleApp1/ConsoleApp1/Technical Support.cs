
using System;
using System.Collections.Generic;

class Ticket
{
    public int TicketId { get; set; }
    public string Description { get; set; }
    public string Status { get; set; }

    public Ticket(int id, string description, string status)
    {
        TicketId = id;
        Description = description;
        Status = status;
    }

    public void Display()
    {
        Console.WriteLine($"{TicketId,-10} {Description,-25} {Status}");
    }
}

class TechnicalSupport
{
    static void tech(string[] args)
    {
        Queue<Ticket> pendingTickets = new Queue<Ticket>();
        Stack<Ticket> resolvedTickets = new Stack<Ticket>();

        // Initialize the queue
        pendingTickets.Enqueue(new Ticket(101, "Password reset", "Pending"));
        pendingTickets.Enqueue(new Ticket(102, "Network issue", "Pending"));
        pendingTickets.Enqueue(new Ticket(103, "Software installation", "Pending"));
        pendingTickets.Enqueue(new Ticket(104, "Printer issue", "Pending"));
        pendingTickets.Enqueue(new Ticket(105, "Email configuration", "Pending"));

        int choice;

        do
        {
            Console.WriteLine("\n===== TICKET MANAGEMENT SYSTEM =====");
            Console.WriteLine("1. Add new ticket");
            Console.WriteLine("2. Process ticket");
            Console.WriteLine("3. Display pending tickets");
            Console.WriteLine("4. Display most recently resolved ticket");
            Console.WriteLine("5. Reopen most recently resolved ticket");
            Console.WriteLine("6. Display ticket counts");
            Console.WriteLine("7. Exit");

            Console.Write("\nEnter your choice: ");
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                // 1. Add new ticket
                case 1:
                    Console.Write("Enter Ticket ID: ");
                    int id = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter Description: ");
                    string description = Console.ReadLine() ?? "";

                    Ticket newTicket = new Ticket(id, description, "Pending");

                    pendingTickets.Enqueue(newTicket);

                    Console.WriteLine("Ticket added successfully!");
                    break;

                // 2. Process ticket
                case 2:
                    if (pendingTickets.Count > 0)
                    {
                        Ticket ticket = pendingTickets.Dequeue();

                        ticket.Status = "Resolved";

                        resolvedTickets.Push(ticket);

                        Console.WriteLine("Ticket processed successfully!");
                        ticket.Display();
                    }
                    else
                    {
                        Console.WriteLine("No pending tickets available.");
                    }
                    break;

                // 3. Display pending tickets
                case 3:
                    Console.WriteLine("\n--- Pending Tickets ---");
                    Console.WriteLine("ID        Description               Status");

                    if (pendingTickets.Count == 0)
                    {
                        Console.WriteLine("No pending tickets.");
                    }
                    else
                    {
                        foreach (Ticket ticket in pendingTickets)
                        {
                            ticket.Display();
                        }
                    }
                    break;

                // 4. Display most recently resolved ticket
                case 4:
                    if (resolvedTickets.Count > 0)
                    {
                        Console.WriteLine("\nMost Recently Resolved Ticket:");
                        resolvedTickets.Peek().Display();
                    }
                    else
                    {
                        Console.WriteLine("No resolved tickets available.");
                    }
                    break;

                // 5. Reopen most recently resolved ticket
                case 5:
                    if (resolvedTickets.Count > 0)
                    {
                        Ticket ticket = resolvedTickets.Pop();

                        ticket.Status = "Pending";

                        pendingTickets.Enqueue(ticket);

                        Console.WriteLine("Ticket reopened successfully!");
                        ticket.Display();
                    }
                    else
                    {
                        Console.WriteLine("No resolved tickets to reopen.");
                    }
                    break;

                // 6. Display pending and resolved counts
                case 6:
                    Console.WriteLine("\n--- Ticket Counts ---");
                    Console.WriteLine($"Pending Tickets: {pendingTickets.Count}");
                    Console.WriteLine($"Resolved Tickets: {resolvedTickets.Count}");
                    break;

                case 7:
                    Console.WriteLine("Exiting program...");
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }

        } while (choice != 7);
    }
}
