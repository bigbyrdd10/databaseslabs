using Microsoft.Data.Sqlite;

namespace DatabasesLab;

/// <summary>
/// Saves and loads found items in a SQLite database file.
/// Every method opens its own connection and closes it before it returns.
/// </summary>
public class LostAndFoundDb
{
    private readonly string connectionString;

    /// <summary>Remembers which database file to use. Nothing is opened yet. (Given)</summary>
    public LostAndFoundDb(string path)
    {
        connectionString = "Data Source=" + path;
    }

    // ---------------------------------------------------------------
    // Part A: save it
    // ---------------------------------------------------------------

    // Opens a database connection using the configured connection string.
    private SqliteConnection Open()
    {
        SqliteConnection connection = new SqliteConnection(connectionString);
        connection.Open();
        return connection;
    }

    // Creates the items table if the database does not already contain it.
    public void CreateTable()
    {
        using SqliteConnection connection = Open();
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            @"CREATE TABLE IF NOT EXISTS items (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                description TEXT NOT NULL,
                location TEXT NOT NULL
            )";
        command.ExecuteNonQuery();
    }

    // Saves a new found item and returns it with the database-assigned id.
    public FoundItem Add(string description, string location)
    {
        FoundItem item = new FoundItem(0, description, location);

        using SqliteConnection connection = Open();
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            @"INSERT INTO items (description, location)
              VALUES (@description, @location)
              RETURNING id";
        command.Parameters.AddWithValue("@description", item.Description);
        command.Parameters.AddWithValue("@location", item.Location);
        int id = Convert.ToInt32(command.ExecuteScalar());
        return new FoundItem(id, item.Description, item.Location);
    }

    // Deletes the item with the given id and reports whether a row was deleted.
    public bool Claim(int id)
    {
        using SqliteConnection connection = Open();
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "DELETE FROM items WHERE id = @id";
        command.Parameters.AddWithValue("@id", id);
        int rowsDeleted = command.ExecuteNonQuery();
        return rowsDeleted == 1;
    }

    // ---------------------------------------------------------------
    // Part B: read it back
    // ---------------------------------------------------------------

    // Reads SELECT results and converts each row into a FoundItem.
    private static List<FoundItem> ReadItems(SqliteCommand command)
    {
        List<FoundItem> items = new List<FoundItem>();
        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            int id = reader.GetInt32(0);
            string description = reader.GetString(1);
            string location = reader.GetString(2);
            items.Add(new FoundItem(id, description, location));
        }
        return items;
    }

    // Returns every item in the table, oldest first.
    public List<FoundItem> All()
    {
        using SqliteConnection connection = Open();
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT id, description, location FROM items ORDER BY id";
        return ReadItems(command);
    }

    // Counts how many items are waiting to be claimed.
    public int Count()
    {
        using SqliteConnection connection = Open();
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM items";
        return Convert.ToInt32(command.ExecuteScalar());
    }

    // Searches descriptions and locations case-insensitively, oldest first.
    public List<FoundItem> Search(string word)
    {
        using SqliteConnection connection = Open();
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            @"SELECT id, description, location FROM items
              WHERE description LIKE @pattern OR location LIKE @pattern
              ORDER BY id";
        command.Parameters.AddWithValue("@pattern", "%" + word.Trim() + "%");
        return ReadItems(command);
    }
}
