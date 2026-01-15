using Microsoft.Data.Sqlite;

using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace WpfApp4.Services
{
    public static class AuthService
    {

        public static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        public static bool VerifyPassword(string input, string storedHash) =>
            HashPassword(input) == storedHash;

        public static Models.User? Login(string username, string password)
        {
            using var conn = DatabaseService.GetConnection();
            conn.Open();
            using var cmd = new SqliteCommand(
                "SELECT Id, Username, PasswordHash, IsAdmin FROM Users WHERE Username = @u", conn);
            cmd.Parameters.AddWithValue("@u", username);
            using var reader = cmd.ExecuteReader();
            if(reader.Read())
            {
                var hash = reader.GetString("PasswordHash");
                if(VerifyPassword(password, hash))
                {
                    return new Models.User
                    {
                        Id = reader.GetInt32("Id"),
                        Username = reader.GetString("Username"),
                        IsAdmin = reader.GetBoolean("IsAdmin")
                    };
                }
            }
            return null;
        }

        public static bool Register(string username, string password)
        {
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                using var cmd = new SqliteCommand(
                    "INSERT INTO Users (Username, PasswordHash, IsAdmin) VALUES (@u, @p, 0)", conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", HashPassword(password));
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false; // Username уже существует
            }
        }
    }
}