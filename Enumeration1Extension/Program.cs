//Extend the original program to add descriptions to each value in the Department and College enumerations and display them using a function.
using System;
using System;

namespace ConsoleApp1
{
    internal class Program
    {
        // Main method
        static void Main(string[] args)
        {
            // Create structure objects
            Department department = new Department();
            College college = new College();

            // Assign values to Department
            department.Name = "CSIT";
            department.Code = 1;

            // Assign values to College
            college.Name = "Kathford College";
            college.Location = "Balkumari";

            // Display Department and College details
            DisplayDepartment(department);
            DisplayCollege(college);

            Console.ReadLine();
        }

        // Method to display Department details
        static void DisplayDepartment(Department dept)
        {
            Console.WriteLine("Department Details:");
            Console.WriteLine("Department Name: " + dept.Name);
            Console.WriteLine("Department Code: " + dept.Code);
        }

        // Method to display College details
        static void DisplayCollege(College college)
        {
            Console.WriteLine("\nCollege Details:");
            Console.WriteLine("College Name: " + college.Name);
            Console.WriteLine("College Location: " + college.Location);
        }
    }

    // Structure for Department
    struct Department
    {
        public string Name;
        public int Code;
    }

    // Structure for College
    struct College
    {
        public string Name;
        public string Location;
    }
}

