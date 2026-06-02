
using Microsoft.Data.Sqlite;
partial class Program
{
    static void Main(string[] args)
    {
        //creazione e apertura connessione al database
        string connectionString = @"Data Source=Habit-Tracker.db";
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        //creazione tabella e inserimento dati
        using var cmd =connection.CreateCommand();
        
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Habits(
            ID INTEGER PRIMARY KEY AUTOINCREMENT, 
            Name TEXT NOT NULL,
            Date TEXT NOT NULL,
            Quantity INTEGER NOT NULL,

            UNIQUE(Name, Date)
            )"; 
        cmd.ExecuteNonQuery();

        cmd.CommandText = @"
            INSERT INTO Habits (Name, Date, Quantity) 
            VALUES 
                ('Running', '2024-06-01', 5),
                ('Reading', '2024-06-01', 30),
                ('Meditation', '2024-06-01', 15),
                ('Running', '2024-06-02', 6),
                ('Reading', '2024-06-02', 25),
                ('Meditation', '2024-06-02', 20)
                ";
        cmd.ExecuteNonQuery();

        //lettura dati
        cmd.CommandText = "SELECT * FROM Habits";
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            Console.WriteLine($"ID: {reader["ID"]}, Name: {reader["Name"]}, Date: {reader["Date"]}, Quantity: {reader["Quantity"]}");
        }
        connection.Close();
    }
}