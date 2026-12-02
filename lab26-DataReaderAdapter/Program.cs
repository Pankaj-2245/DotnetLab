//Create a C# Console Application that connects to MySQL and retrieves all records from the Student table using both MySqlDataReader and MySqlDataAdapter.
using System;
using System.Data;
using MySql.Data.MySqlClient;

class Program
{
    static void Main()
    {
        string connectionString =
            "Server=localhost;Port=3306;Database=StudentDB;Uid=root;Pwd=Idon'tcare;";

        using (MySqlConnection con =
            new MySqlConnection(connectionString))
        {
            // Using MySqlDataReader
            con.Open();

            Console.WriteLine("Using MySqlDataReader:");
            Console.WriteLine("----------------------");

            string query = "SELECT * FROM Student";

            using (MySqlCommand cmd =
                new MySqlCommand(query, con))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                // Display column names
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    Console.Write(reader.GetName(i) + "\t");
                }

                Console.WriteLine();

                // Display records
                while (reader.Read())
                {
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        Console.Write(reader[i] + "\t");
                    }

                    Console.WriteLine();
                }
            }

            con.Close();

            // Using MySqlDataAdapter
            Console.WriteLine("\nUsing MySqlDataAdapter:");
            Console.WriteLine("-----------------------");

            using (MySqlDataAdapter adapter =
                new MySqlDataAdapter(query, con))
            {
                DataTable dt = new DataTable();

                adapter.Fill(dt);

                // Display column names
                foreach (DataColumn column in dt.Columns)
                {
                    Console.Write(column.ColumnName + "\t");
                }

                Console.WriteLine();

                // Display records
                foreach (DataRow row in dt.Rows)
                {
                    foreach (var item in row.ItemArray)
                    {
                        Console.Write(item + "\t");
                    }

                    Console.WriteLine();
                }
            }
        }

        Console.ReadLine();
    }
}
