using System;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;

class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Price { get; set; }
    public int Quantity { get; set; }
}

class Programt
{
    public static async Task Mains(string[] args)
    {
        string connectionString =
            "Server=localhost;Database=TrainingDB;Trusted_Connection=True;TrustServerCertificate=True;";

        using SqlConnection connection =
            new SqlConnection(connectionString);

        await connection.OpenAsync();

        Console.WriteLine("Connected successfully");

        // Insert asynchronously

        int rows = await connection.ExecuteAsync(
            "INSERT INTO Products (Name, Price, Quantity) VALUES (@Name, @Price, @Quantity)",
            new
            {
                Name = "USB Cable",
                Price = 500,
                Quantity = 10
            });

        Console.WriteLine("Rows inserted: " + rows);

        // Read asynchronously

        var products = await connection.QueryAsync<Product>(
            "SELECT * FROM Products ORDER BY Id");

        foreach (var product in products)
        {
            Console.WriteLine(
                $"{product.Id} - {product.Name} - {product.Price}");
        }

        Console.WriteLine("Execution completed");
    }
}