//Write a C# program which stores values in two enumerations, Department and college. it uses two function to display the data contained in department and college enumeration
using System;
namespace lab20_Enumeration1;

class Program
{
   enum Department
   {
    Departmentone = 1,
    Departmenttwo,
    Departmentthree
   }
   enum College{
    Collegeone = 1,
    Collegetwo,
    Collegethree,
    CollegeFour
   }
   static void ListDepartment()
   {
    Console.WriteLine("Pankaj Shah lab 20");
    Console.WriteLine("Departments:");
    foreach(var dept in Enum.GetValues(typeof(Department)))
    {
        Console.WriteLine(dept);
    }
   }

   //Function to display college enumeration values
   static void ListColleges()
   {
    Console.WriteLine("\nColleges:");
    foreach(var college in Enum.GetValues(typeof(College)))
    {
        Console.WriteLine(college);
    }
   }
   static void Main(string[] args)
   {
    ListDepartment();
    ListColleges();
    Console.ReadLine();
   }
}
