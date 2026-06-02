
using Microsoft.Data.Sqlite;
partial class Program
{
    static void InitializeDatabase(SqliteConnection connection)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Habits(
            ID INTEGER PRIMARY KEY AUTOINCREMENT, 
            Name TEXT NOT NULL,
            Date TEXT NOT NULL,
            Quantity INTEGER NOT NULL,

            UNIQUE(Name, Date)
            )";
        cmd.ExecuteNonQuery();
    }

    static void PopulateDatabase(SqliteConnection connection)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            INSERT OR IGNORE INTO Habits (Name, Date, Quantity) 
            VALUES 
                ('Running', '2024-06-01', 5),
                ('Reading', '2024-06-01', 30),
                ('Meditation', '2024-06-01', 15),
                ('Running', '2024-06-02', 6),
                ('Reading', '2024-06-02', 25),
                ('Meditation', '2024-06-02', 20)
                ";
        cmd.ExecuteNonQuery();
    }

    static void InsertHabit(SqliteConnection connection, string name, string date, int quantity)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            INSERT OR IGNORE INTO Habits (Name, Date, Quantity) 
            VALUES (@name, @date, @quantity)";
        cmd.Parameters.AddWithValue("@name", name);
        cmd.Parameters.AddWithValue("@date", date);
        cmd.Parameters.AddWithValue("@quantity", quantity);
        cmd.ExecuteNonQuery();
    }

    static void DeleteHabit(SqliteConnection connection, int id)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            DELETE FROM Habits 
            WHERE ID = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }
    
    static void UpdateHabit(SqliteConnection connection, int id, int quantity)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            UPDATE Habits 
            SET Quantity = @quantity
            WHERE ID = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@quantity", quantity);
        cmd.ExecuteNonQuery();
    }

    static bool ReadHabits(SqliteConnection connection)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM Habits";
        using var reader = cmd.ExecuteReader();
        bool flag = false;
        while (reader.Read())
        {
            flag = true;
            Console.WriteLine($"ID: {reader["ID"]}, Name: {reader["Name"]}, Date: {reader["Date"]}, Quantity: {reader["Quantity"]}");
        }
        return flag;
    }

    static void ResetDatabase(SqliteConnection connection)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "DROP TABLE IF EXISTS Habits";
        cmd.ExecuteNonQuery();
        InitializeDatabase(connection);
    }

    static void Main(string[] args)
    {
        bool flag = false;
        int choice=0;
        if (!File.Exists("Habit-Tracker.db"))
        {
            flag = true;
        }
        //apertura della connessione. Se non esiste il database, viene creato e viene inizializzato
        string connectionString = @"Data Source=Habit-Tracker.db";
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        if (flag)
        {
            InitializeDatabase(connection);
        }


        do
        {
            Console.Clear();
            Console.WriteLine("\t\tHABIT TRACKER");
            Console.WriteLine("1. Insert Habit");
            Console.WriteLine("2. Delete Habit");
            Console.WriteLine("3. Update Habit");
            Console.WriteLine("4. Read Habits");
            Console.WriteLine("5. Populate Database");
            Console.WriteLine("6. Reset Database");
            Console.WriteLine("0. Exit");
            Console.Write("Enter your choice: ");
            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Clear();
                    Console.Write("Enter habit name: ");
                    string name = Console.ReadLine();
                    Console.Write("Enter date (YYYY-MM-DD): ");
                    string date = Console.ReadLine();
                    Console.Write("Enter quantity: ");
                    int quantity = int.Parse(Console.ReadLine());
                    InsertHabit(connection, name, date, quantity);
                    break;
                case 2:
                    Console.Clear();
                    Console.Write("Enter habit ID to delete: ");
                    int idToDelete = int.Parse(Console.ReadLine());
                    DeleteHabit(connection, idToDelete);
                    break;
                case 3:
                    Console.Clear();
                    Console.Write("Enter habit ID to update: ");
                    int idToUpdate = int.Parse(Console.ReadLine());
                    Console.Write("Enter new quantity: ");
                    int newQuantity = int.Parse(Console.ReadLine());
                    UpdateHabit(connection, idToUpdate, newQuantity);
                    break;
                case 4:
                    Console.Clear();
                    bool habitsExist = ReadHabits(connection);
                    if (!habitsExist)
                    {
                        Console.WriteLine("No habits found.");
                    }
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                    break;
                case 5:
                    Console.Clear();
                    PopulateDatabase(connection);
                    Console.WriteLine("Database populated with sample data.");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                    break;
                case 6:
                    Console.Clear();
                    Console.WriteLine("Database Resetted, press any key to continue...");
                    ResetDatabase(connection);
                    Console.ReadKey();
                    break;
                case 0:
                    Console.Clear();
                    Console.WriteLine("Exiting...");
                    Console.ReadKey();
                    break;
                default:
                    Console.Clear();
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }while (choice != 0);
    }
}