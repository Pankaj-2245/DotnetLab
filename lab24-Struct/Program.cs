//Write a C# program which stores values in two struct, Department and college. it uses two function to display the data contained in department and college structure



using System;
using System.ComponentModel;

class Program
{
    // Define Department structure
    struct Department
    {
        public string DepartmentName;
        public string HOD;
        public int TotalStudents;
    }

    // Define College structure
    struct College
    {
        public string CollegeName;
        public string Address;
        public string Principal;
    }

    // Function to display Department details
    static void DisplayDepartment(Department dept)
    {
        Console.WriteLine("Department Details:");
        Console.WriteLine("Department Name: " + dept.DepartmentName);
        Console.WriteLine("HOD: " + dept.HOD);
        Console.WriteLine("Total Students: " + dept.TotalStudents);
    }

    // Function to display College details
    static void DisplayCollege(College col)
    {
        Console.WriteLine("\nCollege Details:");
        Console.WriteLine("College Name: " + col.CollegeName);
        Console.WriteLine("Address: " + col.Address);
        Console.WriteLine("Principal: " + col.Principal);
    }

    // Main function
    static void Main(string[] args)
    {
        Console.WriteLine("Pankaj Shah lab24\n");
        // Create Department structure variable
        Department d = new Department();
        d.DepartmentName = "Computer Science";
        d.HOD = "Mr. John";
        d.TotalStudents = 100;

        // Create College structure variable
        College c = new College();
        c.CollegeName = "ABC College";
        c.Address = "Kathmandu";
        c.Principal = "Dr. Bista";
        

        // Call display functions
        DisplayDepartment(d);
        DisplayCollege(c);

        Console.ReadKey();
    }
}
