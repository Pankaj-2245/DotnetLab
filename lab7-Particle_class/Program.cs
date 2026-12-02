namespace partialclass;

class Program
{
    static void Main(string[] args)
    {
        // Create object of Hospital class
        Hospital hospital = new Hospital();

        // Assign values
        hospital.HospitalId = 101;
        hospital.HospitalName = "Pankaj Hospital";
        hospital.Location = "Kathmandu";
        hospital.Capacity = 1000;

        // Display all hospital details
        Console.WriteLine("Pankaj Shah lab 7");
        Console.WriteLine("Hospital Details");
        Console.WriteLine("----------------");

        hospital.DisplayHospital();
        hospital.DisplayLocation();
    }
}
