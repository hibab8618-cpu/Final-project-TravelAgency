using Microsoft.Data.Sqlite;
using TravelAgency.Models;

namespace TravelAgency.Data
{
    // All the SQL for the Customers table (Create, Read, Update, Delete).
    public class CustomerRepository
    {
        // READ: all customers. "search" filters by name, phone or passport (LIKE).
        public List<Customer> GetAll(string search)
        {
            List<Customer> list = new List<Customer>();

            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"SELECT Id, FullName, Phone, Email, PassportNo, Nationality, DateOfBirth
                                FROM Customers
                                WHERE FullName LIKE $search OR Phone LIKE $search OR PassportNo LIKE $search
                                ORDER BY FullName;";
            cmd.Parameters.AddWithValue("$search", "%" + search + "%");

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Customer c = new Customer();
                c.Id = reader.GetInt32(0);
                c.FullName = reader.GetString(1);
                c.Phone = reader.GetString(2);
                c.Email = reader.IsDBNull(3) ? "" : reader.GetString(3);   // Email can be empty (NULL)
                c.PassportNo = reader.GetString(4);
                c.Nationality = reader.IsDBNull(5) ? "" : reader.GetString(5);
                c.DateOfBirth = reader.GetString(6);
                list.Add(c);
            }
            return list;
        }

        // READ one value: the name of a customer (used by the Bookings list).
        public string GetName(int id)
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT FullName FROM Customers WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$id", id);
            return (string)cmd.ExecuteScalar();
        }

        // CREATE
        public void Add(Customer c)
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"INSERT INTO Customers (FullName, Phone, Email, PassportNo, Nationality, DateOfBirth)
                                VALUES ($name, $phone, $email, $passport, $nationality, $birth);";
            cmd.Parameters.AddWithValue("$name", c.FullName);
            cmd.Parameters.AddWithValue("$phone", c.Phone);
            cmd.Parameters.AddWithValue("$email", c.Email);
            cmd.Parameters.AddWithValue("$passport", c.PassportNo);
            cmd.Parameters.AddWithValue("$nationality", c.Nationality);
            cmd.Parameters.AddWithValue("$birth", c.DateOfBirth);
            cmd.ExecuteNonQuery();
        }

        // UPDATE (WHERE Id = ... changes only this customer)
        public void Update(Customer c)
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"UPDATE Customers
                                SET FullName = $name, Phone = $phone, Email = $email, PassportNo = $passport,
                                    Nationality = $nationality, DateOfBirth = $birth
                                WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$name", c.FullName);
            cmd.Parameters.AddWithValue("$phone", c.Phone);
            cmd.Parameters.AddWithValue("$email", c.Email);
            cmd.Parameters.AddWithValue("$passport", c.PassportNo);
            cmd.Parameters.AddWithValue("$nationality", c.Nationality);
            cmd.Parameters.AddWithValue("$birth", c.DateOfBirth);
            cmd.Parameters.AddWithValue("$id", c.Id);
            cmd.ExecuteNonQuery();
        }

        // DELETE (SQLite refuses if the customer has bookings: FOREIGN KEY)
        public void Delete(int id)
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "DELETE FROM Customers WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        // Is this passport already used by another customer?
        public bool PassportExists(string passport, int exceptId)
        {
            using var con = Db.GetConnection();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Customers WHERE PassportNo = $passport AND Id <> $id;";
            cmd.Parameters.AddWithValue("$passport", passport);
            cmd.Parameters.AddWithValue("$id", exceptId);
            long count = (long)cmd.ExecuteScalar();
            return count > 0;
        }
    }
}
