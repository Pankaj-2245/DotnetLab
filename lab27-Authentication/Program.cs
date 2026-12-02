//Create a C# Console Application that accepts a username and password, connects to MySQL, validates the credentials against tblUser, and displays an appropriate login message.
using System;
using MySql.Data.MySqlClient;

class Program
{
    static void Main()
    {
        string connectionString =
            "Server=localhost;Port=3306;Database=EmployeeDB;Uid=root;Pwd=Idon'tcare;";

        Console.Write("Enter Username: ");
        string username = Console.ReadLine();

        Console.Write("Enter Password: ");
        string password = Console.ReadLine();

        using (MySqlConnection con =
            new MySqlConnection(connectionString))
        {
            con.Open();

            string query = @"SELECT COUNT(*) FROM tblUser
                             WHERE Username = @username
                             AND Password = @password";

            using (MySqlCommand cmd =
                new MySqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue(
                    "@username", username);

                cmd.Parameters.AddWithValue(
                    "@password", password);

                int result = Convert.ToInt32(
                    cmd.ExecuteScalar());

                if (result > 0)
                {
                    Console.WriteLine("\nLogin Successful!");
                    Console.WriteLine(
                        "Welcome, " + username);
                }
                else
                {
                    Console.WriteLine(
                        "\nInvalid Username or Password!");

                    Console.WriteLine(
                        "Login Unsuccessful!");
                }
            }
        }

        Console.ReadLine();
    }
}
