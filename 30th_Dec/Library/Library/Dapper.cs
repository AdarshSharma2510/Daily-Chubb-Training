using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Dapper;
using Library;

public class Dappers
{
    static string connectionString =
        "Server=localhost;Database=LibraryPracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";

    static void Main(string[] args)
    {
        RunExercises().GetAwaiter().GetResult();
    }

    static async Task RunExercises()
    {
        Display();

        ReadBookById();

        InsertAndUpdate();

        Delete();

        await AsyncOperations();
    }
    // 1.
    static void Display()
    {
        using SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();

        string query = "SELECT * FROM Books";

        var books = connection.Query<Book>(query).ToList();
        Console.WriteLine("---All Books ---");

        foreach (var book in books)
        {
            Console.WriteLine(
                $"{book.Id} | {book.Title} | " +
                $"{book.Category} | {book.AvailableCopies}"
            );
        }
    }

    // 2.
    static void ReadBookById()
    {
        int id = 4;
        using SqlConnection connection = new SqlConnection( connectionString);
        connection.Open();

        string query = "SELECT * FROM Books WHERE Id = @Id";

        Book? book = connection.QueryFirstOrDefault<Book>(query, new { Id = id });

        if (book == null)
        {
            Console.WriteLine("Book not available");
        }
        else
        {
            Console.WriteLine("\nBook Found:");
            Console.WriteLine($"ID: {book.Id}");
            Console.WriteLine($"Title: {book.Title}");
            Console.WriteLine($"Category: {book.Category}");
            Console.WriteLine(
                $"Available Copies: {book.AvailableCopies}");
        }
    }

    static void InsertAndUpdate()
    {
        using SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();

        string insertQuery = @"
            INSERT INTO Books (Title, Category, AvailableCopies)
            VALUES (@Title, @Category, @Copies);

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        int bookId = connection.QuerySingle<int>(insertQuery, new
        {
            Title = "Computer Networks",
            Category = "Technology",
            Copies = 4
        });

        Console.WriteLine($"\nInserted Book ID: {bookId}");

        string updateQuery = @"
            UPDATE Books
            SET AvailableCopies = @Copies
            WHERE Id = @Id";

        int updated = connection.Execute(updateQuery, new
        {
            Copies = 9,
            Id = bookId
        });

        Console.WriteLine($"Updated rows: {updated}");
    }

    static void Delete()
    {
        using SqlConnection connection = new SqlConnection(connectionString);

        connection.Open();
        string findQuery = @"SELECT TOP 1 Id FROM Books
                             WHERE Title = @Title
                             ORDER BY Id DESC";

        int bookId = connection.QuerySingle<int>(
            findQuery,
            new { Title = "Computer Networks" });

        string deleteQuery =
            "DELETE FROM Books WHERE Id = @Id";

        int deleted = connection.Execute(
            deleteQuery,
            new { Id = bookId });

        Console.WriteLine($"\nDeleted rows: {deleted}");
    }

    static async Task AsyncOperations()
    {
        await using SqlConnection connection = new SqlConnection( connectionString );

        await connection.OpenAsync();

        string selectQuery = "SELECT * FROM Books";

        var books = await connection.QueryAsync<Book>(selectQuery);

        Console.WriteLine("\n--- Async Book Retrieval ---");

        foreach (var book in books)
        {
            Console.WriteLine(
                $"{book.Id} | {book.Title} | {book.Category}");
        }

        string insertQuery = @"
            INSERT INTO Books (Title, Category, AvailableCopies)
            VALUES (@Title, @Category, @Copies)";

        int inserted = await connection.ExecuteAsync(
            insertQuery,
            new
            {
                Title = "Nature Guide",
                Category = "Science",
                Copies = 3
            });

        Console.WriteLine(
            $"\nNature Guide inserted. Rows affected: {inserted}");

    }
}