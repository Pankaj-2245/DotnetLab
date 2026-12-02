
namespace LINQEmployeeLab
{
    // Employee Table
    class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public int Salary { get; set; }
        public DateTime RegDate { get; set; }
        public DateTime Dob { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // ============================================
            // EMPLOYEE TABLE
            // ============================================

            List<Employee> tblEmployee = new List<Employee>
            {
                new Employee
                {
                    Id = 1,
                    Name = "Sunil Chaudhary",
                    Gender = "Male",
                    Country = "Nepal",
                    Salary = 40000,
                    RegDate = new DateTime(2024, 8, 21),
                    Dob = new DateTime(1999, 8, 27)
                },

                new Employee
                {
                    Id = 2,
                    Name = "Suraj Sapkota",
                    Gender = "Male",
                    Country = "Nepal",
                    Salary = 50000,
                    RegDate = new DateTime(2024, 8, 22),
                    Dob = new DateTime(1998, 1, 3)
                },

                new Employee
                {
                    Id = 3,
                    Name = "Sita Thapa",
                    Gender = "Female",
                    Country = "China",
                    Salary = 80000,
                    RegDate = new DateTime(2024, 8, 27),
                    Dob = new DateTime(1997, 2, 24)
                },

                new Employee
                {
                    Id = 4,
                    Name = "Mohan Ghimire",
                    Gender = "Male",
                    Country = "India",
                    Salary = 30000,
                    RegDate = new DateTime(2024, 8, 26),
                    Dob = new DateTime(1995, 5, 26)
                },

                new Employee
                {
                    Id = 5,
                    Name = "Dina Shrestha",
                    Gender = "Female",
                    Country = "Nepal",
                    Salary = 20000,
                    RegDate = new DateTime(2024, 8, 25),
                    Dob = new DateTime(1994, 8, 27)
                },

                new Employee
                {
                    Id = 6,
                    Name = "Ritesh Kafle",
                    Gender = "Male",
                    Country = "India",
                    Salary = 50000,
                    RegDate = new DateTime(2024, 8, 25),
                    Dob = new DateTime(1997, 8, 27)
                },

                new Employee
                {
                    Id = 7,
                    Name = "Rima Nepal",
                    Gender = "Female",
                    Country = "India",
                    Salary = 90000,
                    RegDate = new DateTime(2024, 8, 26),
                    Dob = new DateTime(2000, 8, 27)
                }
            };


            // ============================================
            // 1. FETCH ALL RECORDS FROM TABLE
            // ============================================

            Console.WriteLine("Pankaj Shah lab 9");

            Console.WriteLine("\n1. Fetch all records from table:");

            var q1 = from e in tblEmployee
                     select e;

            DisplayEmployees(q1);


            // ============================================
            // 2. FETCH ALL RECORDS WITH NAME ASCENDING
            // ============================================

            Console.WriteLine("\n2. Fetch all records from table with Name ascending order:");

            var q2 = from e in tblEmployee
                     orderby e.Name ascending
                     select e;

            DisplayEmployees(q2);


            // ============================================
            // 3. FETCH ALL RECORDS WITH NAME DESCENDING
            // ============================================

            Console.WriteLine("\n3. Fetch all records from table with Name descending order:");

            var q3 = from e in tblEmployee
                     orderby e.Name descending
                     select e;

            DisplayEmployees(q3);


            // ============================================
            // 4. FETCH TOP 3 RECORDS
            // ============================================

            Console.WriteLine("\n4. Fetch top 3 records from table:");

            var q4 = tblEmployee.Take(3);

            DisplayEmployees(q4);


            // ============================================
            // 5. FIND AVERAGE SALARY
            // ============================================

            Console.WriteLine("\n5. Find average salary from given table:");

            var q5 = tblEmployee.Average(e => e.Salary);

            Console.WriteLine("Average Salary = " + q5);


            // ============================================
            // 6. COUNTRY IS NEPAL AND CHINA
            // ============================================

            Console.WriteLine("\n6. Fetch all employees whose country is Nepal and China:");

            var q6 = from e in tblEmployee
                     where e.Country == "Nepal" ||
                           e.Country == "China"
                     select e;

            DisplayEmployees(q6);


            // ============================================
            // 7. REGISTERED IN AUGUST MONTH
            // ============================================

            Console.WriteLine("\n7. Fetch all records of employees registered in August month:");

            var q7 = from e in tblEmployee
                     where e.RegDate.Month == 8
                     select e;

            DisplayEmployees(q7);


            // ============================================
            // 8. REGISTERED BETWEEN 8/26/2024 AND 8/28/2024
            // ============================================

            Console.WriteLine("\n8. Fetch all records of employees registered between 8/26/2024 and 8/28/2024:");

            DateTime startDate = new DateTime(2024, 8, 26);
            DateTime endDate = new DateTime(2024, 8, 29);

            var q8 = from e in tblEmployee
                     where e.RegDate >= startDate &&
                           e.RegDate < endDate
                     select e;

            DisplayEmployees(q8);


            // ============================================
            // 9. ORDER BY NAME ASCENDING THEN BY SALARY
            // ============================================

            Console.WriteLine("\n9. Fetch all records by ordering in Name ascending order then by Salary:");

            var q9 = from e in tblEmployee
                     orderby e.Name ascending, e.Salary ascending
                     select e;

            DisplayEmployees(q9);


            // ============================================
            // 10. COUNTRY NEPAL AND SALARY ABOVE 60000
            // ============================================

            Console.WriteLine("\n10. Fetch all records whose country is Nepal and salary is above 60000:");

            var q10 = from e in tblEmployee
                      where e.Country == "Nepal" &&
                            e.Salary > 60000
                      select e;

            DisplayEmployees(q10);


            // ============================================
            // 11. SUM OF ALL SALARIES
            // ============================================

            Console.WriteLine("\n11. Get sum of salaries of all employees:");

            var q11 = tblEmployee.Sum(e => e.Salary);

            Console.WriteLine("Total Salary = " + q11);


            // ============================================
            // 12. MAXIMUM SALARY
            // ============================================

            Console.WriteLine("\n12. Get maximum salary from employee table:");

            var q12 = tblEmployee.Max(e => e.Salary);

            Console.WriteLine("Maximum Salary = " + q12);


            // ============================================
            // 13. MINIMUM SALARY
            // ============================================

            Console.WriteLine("\n13. Get minimum salary from employee table:");

            var q13 = tblEmployee.Min(e => e.Salary);

            Console.WriteLine("Minimum Salary = " + q13);


            // ============================================
            // 14. GET ID, NAME AND SALARY
            // ============================================

            Console.WriteLine("\n14. Get Id, Name and Salary from table:");

            var q14 = from e in tblEmployee
                      select new
                      {
                          e.Id,
                          e.Name,
                          e.Salary
                      };

            foreach (var e in q14)
            {
                Console.WriteLine(
                    $"Id: {e.Id}, Name: {e.Name}, Salary: {e.Salary}"
                );
            }


            // ============================================
            // 15. GET ID, NAME AND 30% OF SALARY
            // ============================================

            Console.WriteLine("\n15. Get Id, Name and 30% of Salary from table:");

            var q15 = from e in tblEmployee
                      select new
                      {
                          e.Id,
                          e.Name,
                          Salary30Percent = e.Salary * 0.30
                      };

            foreach (var e in q15)
            {
                Console.WriteLine(
                    $"Id: {e.Id}, Name: {e.Name}, 30% Salary: {e.Salary30Percent}"
                );
            }


            // ============================================
            // 16. NAME STARTS WITH 'S'
            // ============================================

            Console.WriteLine("\n16. Get all records where Name starts with 'S':");

            var q16 = from e in tblEmployee
                      where e.Name.StartsWith("S")
                      select e;

            DisplayEmployees(q16);


            // ============================================
            // 17. NUMBER OF FEMALE EMPLOYEES
            // ============================================

            Console.WriteLine("\n17. Get the number of Female employees:");

            var q17 = tblEmployee.Count(
                e => e.Gender == "Female"
            );

            Console.WriteLine("Number of Female Employees = " + q17);


            // ============================================
            // 18. NUMBER OF MALE AND FEMALE EMPLOYEES
            // ============================================

            Console.WriteLine("\n18. Get number of Male and Female employees:");

            var q18 = from e in tblEmployee
                      group e by e.Gender into genderGroup
                      select new
                      {
                          Gender = genderGroup.Key,
                          NumberOfEmployees = genderGroup.Count()
                      };

            foreach (var e in q18)
            {
                Console.WriteLine(
                    $"Gender: {e.Gender}, Number of Employees: {e.NumberOfEmployees}"
                );
            }


            // ============================================
            // 19. SUM OF SALARIES ACCORDING TO GENDER
            // ============================================

            Console.WriteLine("\n19. Get sum of salaries for employees as per Gender:");

            var q19 = from e in tblEmployee
                      group e by e.Gender into genderGroup
                      select new
                      {
                          Gender = genderGroup.Key,
                          TotalSalary = genderGroup.Sum(e => e.Salary)
                      };

            foreach (var e in q19)
            {
                Console.WriteLine(
                    $"Gender: {e.Gender}, Total Salary: {e.TotalSalary}"
                );
            }


            // ============================================
            // END
            // ============================================

            Console.WriteLine("\nAll 19 LINQ operations completed.");
            Console.ReadKey();
        }


        // ============================================
        // DISPLAY EMPLOYEE RECORDS
        // ============================================

        static void DisplayEmployees(
            IEnumerable<Employee> employees
        )
        {
            foreach (var e in employees)
            {
                Console.WriteLine(
                    $"Id: {e.Id}, " +
                    $"Name: {e.Name}, " +
                    $"Gender: {e.Gender}, " +
                    $"Country: {e.Country}, " +
                    $"Salary: {e.Salary}, " +
                    $"RegDate: {e.RegDate:MM/dd/yyyy}, " +
                    $"Dob: {e.Dob:MM/dd/yyyy}"
                );
            }
        }
    }
}