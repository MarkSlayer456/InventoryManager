using Microsoft.Data.Sqlite;
using System;
using System.Data.Common;
using System.Data.SqlTypes;

public class Database 
{
    private string connectionString = "Data Source=inventory.db";

    public Database() 
    {
        Init();
    }

    public void DeleteDatabase()
    {
        Console.WriteLine("Deleting database if it exists...");
        using var connection = new SqliteConnection(connectionString);

        connection.Open();

        string deleteTable = 
        @"
        DROP TABLE IF EXISTS items;
        ";

        using var command = new SqliteCommand(deleteTable, connection);
        command.ExecuteNonQuery();
    }

    public void Init() 
    {
        Console.WriteLine("Database init...");
        using var connection = new SqliteConnection(connectionString);

        connection.Open();

        string createTable = 
        @"
        CREATE TABLE IF NOT EXISTS items (
        id INTEGER PRIMARY KEY,
        name TEXT NOT NULL,
        quantity INTEGER NOT NULL,
        price DOUBLE
        );
        ";

        using var command = new SqliteCommand(createTable, connection);
        command.ExecuteNonQuery();
    }

    public bool InsertItem(Item item) 
    {
        if(GetItem(item.Id) != null) 
        {
            return false;
        }
        using var connection = new SqliteConnection(connectionString);

        connection.Open();

        string insert = "INSERT INTO items (id, name, quantity, price) VALUES (@id, @name, @quantity, @price);";

        using var command = new SqliteCommand(insert, connection);
        command.Parameters.AddWithValue("@id", item.Id);
        command.Parameters.AddWithValue("@name", item.Name);
        command.Parameters.AddWithValue("@quantity", item.Quantity);
        command.Parameters.AddWithValue("@price", item.Price);

        command.ExecuteNonQuery();
        return true;
    }

    public Item? GetItem(int id) 
    {
        using var connection = new SqliteConnection(connectionString);

        connection.Open();

        string select = "SELECT * FROM items where id = @id;";

        using var command = new SqliteCommand(select, connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();
        if(reader.Read()) 
        {
            int itemId = reader.GetInt32(0);
            string name = reader.GetString(1);
            int quantity = reader.GetInt32(2);
            double price = reader.GetDouble(3);
            return new Item(id, name, quantity, price);
        }
        return null;
    }

    public bool UpdateItem(int id, string newName, int newQuantity, double newPrice)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        string update = 
        @" UPDATE items
        SET name = @name,
            quantity = @quantity,
            price = @price
        WHERE id = @id;
        ";

        using var command = new SqliteCommand(update, connection);
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@name", newName);
        command.Parameters.AddWithValue("@quantity", newQuantity);
        command.Parameters.AddWithValue("@price", newPrice);

        int rowsAffected = command.ExecuteNonQuery();
        if(rowsAffected == 0)
        {
            return false;
        }
        return true;
    }

    public bool DeleteItem(int id)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        string delete = 
        @"DELETE from items WHERE id = @id;";

        using var command = new SqliteCommand(delete, connection);
        command.Parameters.AddWithValue("@id", id);

        int result = command.ExecuteNonQuery();
        if(result > 0)
        {
            return true;
        }
        return false;
    } 

    public List<Item> GetAllItems() 
    {
        List<Item> items = new List<Item>();
        using var connection = new SqliteConnection(connectionString);

        connection.Open();

        string select = "SELECT * FROM items;";

        using var command = new SqliteCommand(select, connection);

        using var reader = command.ExecuteReader();
        while(reader.Read()) 
        {
            int itemId = reader.GetInt32(0);
            string name = reader.GetString(1);
            int quantity = reader.GetInt32(2);
            double price = reader.GetDouble(3);
            items.Add(new Item(itemId, name, quantity, price));
        }
        return items;
    }

    public SqliteConnection GetConnection()
    {
        return new SqliteConnection(connectionString);
    }
}