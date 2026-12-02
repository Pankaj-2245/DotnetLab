// Create an Employee table with fields (ID, Name, Salary, Gender) and perform the following operations using Entity Framework:
// 1. Insert five employee records.
// 2. Retrieve names whose salary is greater than 5000 and gender is Female.
// 3. Delete the employee whose ID is 1.
// 4. Retrieve the last three records from the Employee table.



using lab28_EntityFramework;
using System;

using System.Linq;

class Program
{
    static void Main()
    {
        using (EmployeeContext db = new EmployeeContext())
        {
            // Create database and table if they do not exist
            db.Database.EnsureCreated();

            // 1. Insert 5 employee records

            db.Employees.RemoveRange(db.Employees);
            db.SaveChanges();  

            Employee[] employees =
            {
                new Employee
                {
                    ID = 1,
                    Name = "Ram",
                    Salary = 4000,
                    Gender = "Male"
                },

                new Employee
                {
                    ID = 2,
                    Name = "Sita",
                    Salary = 6000,
                    Gender = "Female"
                },

                new Employee
                {
                    ID = 3,
                    Name = "Hari",
                    Salary = 7000,
                    Gender = "Male"
                },

                new Employee
                {
                    ID = 4,
                    Name = "Gita",
                    Salary = 8000,
                    Gender = "Female"
                },

                new Employee
                {
                    ID = 5,
                    Name = "Shyam",
                    Salary = 5500,
                    Gender = "Male"
                }
            };

            db.Employees.AddRange(employees);
            db.SaveChanges();

            Console.WriteLine(
                "5 Employee Records Inserted Successfully!");

            // 2. Retrieve female employees
            // whose salary is greater than 5000

            Console.WriteLine(
                "\nFemale Employees with Salary > 5000:");

            var result = db.Employees
                .Where(e => e.Salary > 5000 &&
                            e.Gender == "Female")
                .Select(e => e.Name)
                .ToList();

            foreach (var name in result)
            {
                Console.WriteLine(name);
            }

            // 3. Delete employee whose ID is 1

            Employee emp = db.Employees
                .FirstOrDefault(e => e.ID == 1);

            if (emp != null)
            {
                db.Employees.Remove(emp);
                db.SaveChanges();

                Console.WriteLine(
                    "\nEmployee with ID 1 Deleted Successfully!");
            }
            else
            {
                Console.WriteLine(
                    "\nEmployee with ID 1 Not Found!");
            }

            // 4. Retrieve last 3 records

            Console.WriteLine(
                "\nLast 3 Employee Records:");

            var lastRecords = db.Employees
                .OrderByDescending(e => e.ID)
                .Take(3)
                .ToList();

            // Display selected records in ascending ID order
            lastRecords.Reverse();

            foreach (var employee in lastRecords)
            {
                Console.WriteLine(
                    "ID: " + employee.ID +
                    ", Name: " + employee.Name +
                    ", Salary: " + employee.Salary +
                    ", Gender: " + employee.Gender
                );
            }
        }

        Console.ReadLine();
    }
}
