//Create a C# program that stores values in an enumeration VehicleType and displays the fuel type for each vehicle (e.g., Car = Petrol, Bike = Petrol, Bus = Diesel).
using System;

namespace lab21_Enumeration2
{
    internal class Program
    {
        // Declare VehicleType enum
        enum VehicleType
        {
            Car = 1,
            Bike,
            Bus,
            Truck,
            Van
        }

        // Method to display fuel type based on vehicle
        static void DisplayFuelType(VehicleType vehicle)
        {
            switch (vehicle)
            {
                case VehicleType.Car:
                    Console.WriteLine($"{vehicle} - Petrol");
                    break;

                case VehicleType.Bike:
                    Console.WriteLine($"{vehicle} - Petrol");
                    break;

                case VehicleType.Bus:
                    Console.WriteLine($"{vehicle} - Diesel");
                    break;

                case VehicleType.Truck:
                    Console.WriteLine($"{vehicle} - Diesel");
                    break;

                case VehicleType.Van:
                    Console.WriteLine($"{vehicle} - Diesel");
                    break;

                default:
                    Console.WriteLine("Unknown vehicle type.");
                    break;
            }
        }

        // Main method
        static void Main(string[] args)
        {
            Console.WriteLine("Pankaj Shah lab 21");
            Console.WriteLine(
                "Enter vehicle type (1 for Car, 2 for Bike, 3 for Bus, 4 for Truck, 5 for Van):"
            );

            int vehicleNo = Convert.ToInt32(Console.ReadLine());

            // Convert integer into enum
            VehicleType vehicle = (VehicleType)vehicleNo;

            // Call method
            DisplayFuelType(vehicle);

            Console.ReadLine();
        }
    }
}

