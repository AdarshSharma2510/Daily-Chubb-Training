
using System;
using System.Collections.Generic;

class CourseManager
{
    Dictionary<string, HashSet<string>> courses =
        new Dictionary<string, HashSet<string>>();

    // Initialize courses
    public CourseManager()
    {
        courses.Add("C#", new HashSet<string>
        {
            "Rahul", "Priya", "Amit"
        });

        courses.Add("Angular", new HashSet<string>
        {
            "Priya", "Sneha", "Rahul"
        });

        courses.Add("SQL", new HashSet<string>
        {
            "Amit", "Kiran", "Sneha"
        });
    }

    // 1 and 2. Register participant and prevent duplicates
    public void RegisterParticipant(string course, string participant)
    {
        if (!courses.ContainsKey(course))
        {
            Console.WriteLine("Course does not exist!");
            return;
        }

        bool added = courses[course].Add(participant);

        if (added)
            Console.WriteLine(participant + " registered successfully in " + course);
        else
            Console.WriteLine(participant + " is already registered in " + course);
    }

    // 3. Remove participant
    public void RemoveParticipant(string course, string participant)
    {
        if (!courses.ContainsKey(course))
        {
            Console.WriteLine("Course does not exist!");
            return;
        }

        bool removed = courses[course].Remove(participant);

        if (removed)
            Console.WriteLine(participant + " removed from " + course);
        else
            Console.WriteLine(participant + " is not registered in " + course);
    }

    // 4. Display all unique participants
    public void DisplayAllParticipants()
    {
        HashSet<string> allParticipants = new HashSet<string>();

        foreach (var course in courses)
        {
            foreach (string participant in course.Value)
            {
                allParticipants.Add(participant);
            }
        }

        Console.WriteLine("\nAll Unique Participants:");

        foreach (string participant in allParticipants)
        {
            Console.WriteLine(participant);
        }
    }

    // 5. Participants attending both C# and Angular
    public void DisplayCommonParticipants()
    {
        HashSet<string> common = new HashSet<string>(
            courses["C#"]);

        common.IntersectWith(courses["Angular"]);

        Console.WriteLine("\nParticipants attending both C# and Angular:");

        foreach (string participant in common)
        {
            Console.WriteLine(participant);
        }
    }

    // 6. Participants attending all three courses
    public void DisplayAllThreeCourses()
    {
        HashSet<string> common = new HashSet<string>(
            courses["C#"]);

        common.IntersectWith(courses["Angular"]);
        common.IntersectWith(courses["SQL"]);

        Console.WriteLine("\nParticipants attending all three courses:");

        if (common.Count == 0)
            Console.WriteLine("No common participants found.");

        foreach (string participant in common)
        {
            Console.WriteLine(participant);
        }
    }

    // 7. Display course-wise participant count
    public void DisplayCourseCounts()
    {
        Console.WriteLine("\nCourse-wise Participant Count:");

        foreach (var course in courses)
        {
            Console.WriteLine(course.Key + " : " + course.Value.Count);
        }
    }

    // 8. Total unique participants
    public void DisplayTotalUniqueParticipants()
    {
        HashSet<string> allParticipants = new HashSet<string>();

        foreach (var course in courses)
        {
            foreach (string participant in course.Value)
            {
                allParticipants.Add(participant);
            }
        }

        Console.WriteLine("\nTotal Unique Participants: " +
            allParticipants.Count);
    }
}

class Registration
{
    static void reg(string[] args)
    {
        CourseManager manager = new CourseManager();

        int choice;

        do
        {
            Console.WriteLine("\n===== COURSE MANAGEMENT SYSTEM =====");
            Console.WriteLine("1. Register Participant");
            Console.WriteLine("2. Remove Participant");
            Console.WriteLine("3. Display All Unique Participants");
            Console.WriteLine("4. Participants in C# and Angular");
            Console.WriteLine("5. Participants in All Three Courses");
            Console.WriteLine("6. Course-wise Participant Count");
            Console.WriteLine("7. Total Unique Participants");
            Console.WriteLine("8. Exit");

            Console.Write("\nEnter choice: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Please enter a valid number.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    Console.Write("Enter course name: ");
                    string course = Console.ReadLine() ?? "";

                    Console.Write("Enter participant name: ");
                    string participant = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(participant))
                    {
                        Console.WriteLine("Participant name cannot be empty.");
                        break;
                    }

                    manager.RegisterParticipant(course, participant);
                    break;

                case 2:
                    Console.Write("Enter course name: ");
                    course = Console.ReadLine() ?? "";

                    Console.Write("Enter participant name: ");
                    participant = Console.ReadLine() ?? "";

                    manager.RemoveParticipant(course, participant);
                    break;

                case 3:
                    manager.DisplayAllParticipants();
                    break;

                case 4:
                    manager.DisplayCommonParticipants();
                    break;

                case 5:
                    manager.DisplayAllThreeCourses();
                    break;

                case 6:
                    manager.DisplayCourseCounts();
                    break;

                case 7:
                    manager.DisplayTotalUniqueParticipants();
                    break;

                case 8:
                    Console.WriteLine("Exiting...");
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }

        } while (choice != 8);
    }
}
