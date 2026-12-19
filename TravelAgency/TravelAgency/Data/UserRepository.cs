using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;
using TravelAgency.Models;

namespace TravelAgency.Data
{
    // All the SQL for the Users table + login.
    public class UserRepository
    {
        // Passwords are never saved as plain text (Week 13 checklist: "Password hashing — SHA-256").
        // SHA-256 turns "admin123" into a long code that cannot be turned back.
        public static string HashPassword(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }

        // LOGIN: returns the user when username + password are correct, otherwise null.
        public User Login(string username, string password)
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"SELECT Id, Username, FullName, Role, IsActive FROM Users
                                WHERE Username = $username AND PasswordHash = $hash;";
            cmd.Parameters.AddWithValue("$username", username);
            cmd.Parameters.AddWithValue("$hash", HashPassword(password));

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return null;   // wrong username or password

            User user = new User();
            user.Id = reader.GetInt32(0);
            user.Username = reader.GetString(1);
            user.FullName = reader.GetString(2);
            user.Role = reader.GetString(3);
            user.IsActive = reader.GetInt32(4) == 1;
            return user;
        }

        public List<User> GetAll()
        {
            List<User> list = new List<User>();

            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT Id, Username, FullName, Role, IsActive FROM Users ORDER BY Username;";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                User u = new User();
                u.Id = reader.GetInt32(0);
                u.Username = reader.GetString(1);
                u.FullName = reader.GetString(2);
                u.Role = reader.GetString(3);
                u.IsActive = reader.GetInt32(4) == 1;
                list.Add(u);
            }
            return list;
        }

        public bool UsernameExists(string username, int exceptId)
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Users WHERE Username = $username AND Id <> $id;";
            cmd.Parameters.AddWithValue("$username", username);
            cmd.Parameters.AddWithValue("$id", exceptId);
            long count = (long)cmd.ExecuteScalar();
            return count > 0;
        }

        public void Add(User u, string password)
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"INSERT INTO Users (Username, PasswordHash, FullName, Role, IsActive)
                                VALUES ($username, $hash, $fullName, $role, $active);";
            cmd.Parameters.AddWithValue("$username", u.Username);
            cmd.Parameters.AddWithValue("$hash", HashPassword(password));
            cmd.Parameters.AddWithValue("$fullName", u.FullName);
            cmd.Parameters.AddWithValue("$role", u.Role);
            cmd.Parameters.AddWithValue("$active", u.IsActive ? 1 : 0);
            cmd.ExecuteNonQuery();
        }

        // Updates name, role and active. The password changes only when a new one is typed.
        public void Update(User u, string newPassword)
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "UPDATE Users SET Username = $username, FullName = $fullName, Role = $role, IsActive = $active WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$username", u.Username);
            cmd.Parameters.AddWithValue("$fullName", u.FullName);
            cmd.Parameters.AddWithValue("$role", u.Role);
            cmd.Parameters.AddWithValue("$active", u.IsActive ? 1 : 0);
            cmd.Parameters.AddWithValue("$id", u.Id);
            cmd.ExecuteNonQuery();

            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                using var pwCmd = con.CreateCommand();
                pwCmd.CommandText = "UPDATE Users SET PasswordHash = $hash WHERE Id = $id;";
                pwCmd.Parameters.AddWithValue("$hash", HashPassword(newPassword));
                pwCmd.Parameters.AddWithValue("$id", u.Id);
                pwCmd.ExecuteNonQuery();
            }
        }

        // SQLite refuses if the user has made bookings (FOREIGN KEY).
        public void Delete(int id)
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "DELETE FROM Users WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
