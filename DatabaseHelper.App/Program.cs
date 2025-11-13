using DatabaseHelper.SqlServer;
using Microsoft.Data.SqlClient;

namespace DatabaseHelper.App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const string connectionString =
                "Server=.;Database=Northwind;integrated security=true;trustservercertificate=true";

            var db = new DatabaseSql(connectionString);
            var reader = db.ExecuteReader("SELECT * FROM Customers");
            while (reader.Read())
            {
                Console.WriteLine($"{reader["CustomerID"]} - {reader["ContactName"]} - {reader["Country"]}");
            }
            reader.Close();

            //var connection = new SqlConnection(connectionString);
            //var command = connection.CreateCommand();
            //command.CommandText =
            //    "insert into Customers (CustomerName, ContactName, Country) values (@name, @contact, @country)";
            //command.Parameters.AddWithValue("@name", "New Customer");
            //command.Parameters.AddWithValue("@contact", "John Doe");
            //command.Parameters.AddWithValue("@country", "USA");

            //connection.Open();
            //SqlTransaction transaction = connection.BeginTransaction();
            //command.Transaction = transaction;
            //try
            //{
            //    command.ExecuteNonQuery();
            //    transaction.Commit();
            //    Console.WriteLine("Transaction committed.");
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Error: {ex.Message}");
            //    transaction.Rollback();
            //    Console.WriteLine("Transaction rolled back.");
            //}
            //finally
            //{
            //    connection.Close();
            //}
        }
    }
}