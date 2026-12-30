using Microsoft.Data.SqlClient;

public class ADO
{
    static string connectionString = "Server=localhost;Database=LibraryPracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";

    // 1.
    static void Connect()
    {
        using SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();
        Console.WriteLine("Database connected successfully");
        Console.WriteLine();
        connection.Close();
    }

    // 2.
    static void Display()
    {
        using SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();
        string query = "SELECT * FROM Books";

        using SqlCommand command = new SqlCommand(query, connection);

        using SqlDataReader reader = command.ExecuteReader();

        Console.WriteLine("----Showing all book sin library----");

        while (reader.Read())
        {
            Console.WriteLine(
                $"{reader["Id"]} | " +
                $"{reader["Title"]} | " +
                $"{reader["Category"]} | " +
                $"{reader["AvailableCopies"]}"
            );
        }
    }

    // 3.
    static void Filter()
    {
        Console.WriteLine("\nEnter Category: ");
        string category = "Fiction";

        using SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();

        string query = "SELECT * FROM Books WHERE Category = @Category";

        using SqlCommand command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Category", category);

        using SqlDataReader reader = command.ExecuteReader();

        Console.WriteLine("\n--- Filtered Books ---");

        while (reader.Read())
        {
            Console.WriteLine(
                $"{reader["Id"]} | {reader["Title"]} | " +
                $"{reader["AvailableCopies"]}"
            );
        }
    }

    // 4.
    static void InsertBook()
    {
        using SqlConnection connection =
            new SqlConnection(connectionString);

        connection.Open();

        string query = @"
            INSERT INTO Books (Title, Category, AvailableCopies)
            VALUES (@Title, @Category, @Copies)";

        using SqlCommand command =
            new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@Title", "Data Structures");
        command.Parameters.AddWithValue("@Category", "Technology");
        command.Parameters.AddWithValue("@Copies", 5);

        int rows = command.ExecuteNonQuery();

        Console.WriteLine($"\nInserted rows: {rows}");
    }

    // 5. 
    static void UpdateAndDeleteBook()
    {
        using SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();

        string query = @"SELECT TOP 1 FROM Books
                         WHERE Title = @Title
                         ORDER BY Id DESC";
        int bookid;

        using (SqlCommand findCommand = new SqlCommand(query, connection))
        {
            findCommand.Parameters.AddWithValue("@Title", "Data Structures");
            bookid = Convert.ToInt32(findCommand.ExecuteScalar());
        }

        string updateQuery = @"UPDATE Books SET AvailableCopies = @Copies WHERE Id = @Id";

        using (SqlCommand command = new SqlCommand(updateQuery, connection))
        {
            command.Parameters.AddWithValue("@Copies", 7);
            command.Parameters.AddWithValue("@Id", bookid);
            int updated = command.ExecuteNonQuery();
            Console.WriteLine($"Updated Rows: {updated}");
        }

        string deleteQuery = "DELETE FROM Books WHERE Id = @Id";

        using (SqlCommand deleteCommand = new SqlCommand(deleteQuery, connection))
        {
            deleteCommand.Parameters.AddWithValue("@Id", bookid);
            int deleted = deleteCommand.ExecuteNonQuery();
            Console.WriteLine($"Deleted Rows: {deleted}");
        }
    }

    // 6.
    static void CountBooks()
    {
        using SqlConnection connection =
            new SqlConnection(connectionString);

        connection.Open();

        string query = "SELECT COUNT(*) FROM Books";

        using SqlCommand command =
            new SqlCommand(query, connection);

        int count = Convert.ToInt32(command.ExecuteScalar());

        Console.WriteLine($"\nTotal books: {count}");
    }

    // 7. 
    static void Borrow(string loanCode)
    {
        using SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();

        using SqlTransaction transaction = connection.BeginTransaction();

        try
        {
            string updateQuery = @"
                UPDATE Books
                SET AvailableCopies = AvailableCopies - 1
                WHERE Id = 1 AND AvailableCopies > 0";
            using SqlCommand updateCommand = new SqlCommand(updateQuery, connection, transaction);
            int updated = updateCommand.ExecuteNonQuery();

            if (updated == 0)
            {
                throw new Exception("Book not available");
            }
            string insertQuery = @"
                INSERT INTO Loans (LoanCode, BookId, Borrower)
                VALUES (@LoanCode, @BookId, @Borrower)";
            using SqlCommand insertCommand = new SqlCommand(insertQuery, connection, transaction);

            insertCommand.Parameters.AddWithValue("@LoanCode", loanCode);
            insertCommand.Parameters.AddWithValue("@BookId", 1);
            insertCommand.Parameters.AddWithValue("@Borrower", "Anil");

            int inserted = insertCommand.ExecuteNonQuery();

            transaction.Commit();

            Console.WriteLine(
                $"\nLoan {loanCode} successful. " +
                $"Updated: {updated}, Inserted: {inserted}");
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            Console.WriteLine(
                $"\nLoan {loanCode} failed: {ex.Message}");

            Console.WriteLine("Transaction rolled back.");
        }
    }

    public static void Mainsy()
    {
        Connect();
        Display();
        Filter();
        InsertBook();
        UpdateAndDeleteBook();
        CountBooks();
        Borrow("L003");
    }
}