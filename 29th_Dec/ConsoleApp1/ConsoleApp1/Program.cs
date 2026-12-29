using System;
using System.Data;
using Microsoft.Data.SqlClient;

class Program
{
    public static void Main(string[] args)
    {
        string connectionString =
            "Server=localhost;Database=TrainingDB;Trusted_Connection=True;TrustServerCertificate=True;";

        Console.Write("Enter product name: ");

        string name = Console.ReadLine()!;

        using SqlConnection connection =
            new SqlConnection(connectionString);

        connection.Open();

        string query =
            "SELECT * FROM Products WHERE Name = @Name";

        using SqlCommand command =
            new SqlCommand(query, connection);

        command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = name;

        using SqlDataReader reader =
            command.ExecuteReader();

        if (!reader.HasRows)
        {
            Console.WriteLine("No products found");
        }

        while (reader.Read())
        {
            Console.WriteLine(
                $"{reader["Name"]} - {reader["Price"]}"
            );
        }
    }
}