
// Create a program that uses an enumeration DaysOfWeek and a function to display whether a given day is a weekend or a weekday
using System;

namespace lab22_Enum_Days_of_the_week
{
    internal class Program
    {
        // Enumeration for Days of the Week
        enum DaysOfWeek
        {
            Sunday = 1,
            Monday,
            Tuesday,
            Wednesday,
            Thursday,
            Friday,
            Saturday
        }

        // Main method
        static void Main(string[] args)
        {
            Console.WriteLine("Pankaj Shah lab22");
            Console.WriteLine("\nEnter a number (1 for Sunday, 7 for Saturday):");

            // Read user input
            int dayNumber = Convert.ToInt32(Console.ReadLine());

            // Validate the entered number
            if (Enum.IsDefined(typeof(DaysOfWeek), dayNumber))
            {
                // Convert integer into enum
                DaysOfWeek day = (DaysOfWeek)dayNumber;

                // Check whether the day is a weekend or weekday
                CheckWeekendDay(day);
            }
            else
            {
                Console.WriteLine("Invalid input! Please enter a number between 1 and 7.");
            }

            Console.ReadLine();
        }

        // Method to check weekend or weekday
        static void CheckWeekendDay(DaysOfWeek day)
        {
            if (day == DaysOfWeek.Saturday ||
                day == DaysOfWeek.Sunday)
            {
                Console.WriteLine($"{day} is a Weekend.");
            }
            else
            {
                Console.WriteLine($"{day} is a Weekday.");
            }
        }
    }
}
