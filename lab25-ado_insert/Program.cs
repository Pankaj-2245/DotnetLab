
using System;
using MySql.Data.MySqlClient;

class Program
{
    static void Main()
    {
        string connectionString =
            "Server=localhost;Port=3306;Database=EmployeeDB;Uid=root;Pwd=Idon'tcare;";

        using (MySqlConnection con =
            new MySqlConnection(connectionString))
        {
            con.Open();

            // Insert 5 employee records
            string insertQuery = @"INSERT INTO tblEmployee
                (id, name, age, gender, salary)
                VALUES
                (@id, @name, @age, @gender, @salary)";

            object[,] employees =
            {
                { 1, "Ram", 25, "Male", 35000 },
                { 2, "Sita", 28, "Female", 45000 },
                { 3, "Hari", 30, "Male", 55000 },
                { 4, "Gita", 26, "Female", 40000 },
                { 5, "Shyam", 32, "Male", 60000 }
            };

            for (int i = 0; i < 5; i++)
            {
                using (MySqlCommand cmd =
                    new MySqlCommand(insertQuery, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@id", employees[i, 0]);

                    cmd.Parameters.AddWithValue(
                        "@name", employees[i, 1]);

                    cmd.Parameters.AddWithValue(
                        "@age", employees[i, 2]);

                    cmd.Parameters.AddWithValue(
                        "@gender", employees[i, 3]);

                    cmd.Parameters.AddWithValue(
                        "@salary", employees[i, 4]);

                    cmd.ExecuteNonQuery();
                }
            }

            Console.WriteLine(
                "5 Employee Records Inserted Successfully!");

            // Display employees in descending order of salary
            string selectQuery =
                "SELECT * FROM tblEmployee ORDER BY salary DESC";

            using (MySqlCommand cmd =
                new MySqlCommand(selectQuery, con))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                Console.WriteLine("\nEmployee Records:");
                Console.WriteLine("--------------------------------");

                while (reader.Read())
                {
                    Console.WriteLine(
                        "ID: " + reader["id"] +
                        ", Name: " + reader["name"] +
                        ", Age: " + reader["age"] +
                        ", Gender: " + reader["gender"] +
                        ", Salary: " + reader["salary"]
                    );
                }
            }
        }

        Console.ReadLine();
    }
}
