// Services/DatabaseService.cs
using Microsoft.Data.Sqlite;
using System.IO;

namespace WpfApp4.Services
{
    public static class DatabaseService
    {
        private const string DbFileName = "pcstore.db";
        public static string DbPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DbFileName);

        public static void InitializeDatabase()
        {
            using var connection = new SqliteConnection($"Data Source={DbPath}");
            connection.Open();

            var commands = new[]
            {
                @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT UNIQUE NOT NULL,
                    PasswordHash TEXT NOT NULL,
                    IsAdmin INTEGER NOT NULL
                );",
                @"
                CREATE TABLE IF NOT EXISTS Products (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Description TEXT,
                    Price REAL NOT NULL,
                    Stock INTEGER NOT NULL,
                    Category TEXT
                );",
                @"
                CREATE TABLE IF NOT EXISTS Orders (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserId INTEGER NOT NULL,
                    ProductId INTEGER NOT NULL,
                    Quantity INTEGER NOT NULL,
                    OrderDate DATETIME NOT NULL,
                    FOREIGN KEY(UserId) REFERENCES Users(Id),
                    FOREIGN KEY(ProductId) REFERENCES Products(Id)
                );"
            };

            foreach (var sql in commands)
            {
                using var cmd = new SqliteCommand(sql, connection);
                cmd.ExecuteNonQuery();
            }

            // Создать админа, если нет
            using var checkCmd = new SqliteCommand("SELECT COUNT(*) FROM Users WHERE Username = 'admin'", connection);
            var count = (long)checkCmd.ExecuteScalar();
            if (count == 0)
            {
                var hash = AuthService.HashPassword("admin123");
                using var insertCmd = new SqliteCommand(
                    "INSERT INTO Users (Username, PasswordHash, IsAdmin) VALUES (@u, @p, 1)", connection);
                insertCmd.Parameters.AddWithValue("@u", "admin");
                insertCmd.Parameters.AddWithValue("@p", hash);
                insertCmd.ExecuteNonQuery();
            }
        }

        public static SqliteConnection GetConnection() =>
            new SqliteConnection($"Data Source={DbPath}");
    }
}