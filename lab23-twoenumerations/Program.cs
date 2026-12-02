
//Create a C# program that stores values in two enumerations, Courses and Professors. Write two functions to display the data contained in each enumeration.
using System;

class Program
{
    // Define Courses enumeration
    enum Courses
    {
        ComputerScience,
        InformationTechnology,
        SoftwareEngineering,
        DataScience,
        CyberSecurity,
        Net_Centric_Computing,
    }

    // Define Professors enumeration
    enum Professors
    {
        ProfessorJohn,
        ProfessorBob,
        ProfessorHarry,
        ProfessorAlice,
        ProfessorRobert,
        ProfessorRin,
    }

    // Function to display Courses
    static void DisplayCourses()
    {
        Console.WriteLine("Courses:");

        foreach (Courses course in Enum.GetValues(typeof(Courses)))
        {
            Console.WriteLine(course);
        }
    }

    // Function to display Professors
    static void DisplayProfessors()
    {
        Console.WriteLine("\nProfessors:");

        foreach (Professors professor in Enum.GetValues(typeof(Professors)))
        {
            Console.WriteLine(professor);
        }
    }

    // Main function
    static void Main(string[] args)
    {
        Console.WriteLine("Pankaj Shah lab23\n");
        DisplayCourses();
        DisplayProfessors();

        Console.ReadKey();
    }
}
