//Write a C# program to demonstrate how an object serialization into JSON string and Deserialize the JSON string back to object
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;

namespace lab11_Serialization;

public class Userdetails
{
    public int UserId { get; set; }
    public string? UserName { get; set; }
    public string? Location { get; set; }

}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Lab 11: Done by Pankaj Shah\n");
        //Create an object
        Userdetails User = new Userdetails
        {
            UserId = 1,
            UserName = "Pankaj",
            Location = "Nepal"
        };
        //Serialize to Json
        string jsonstring = JsonSerializer.Serialize(User);
        Console.WriteLine("Serialized JSON string: ");
        Console.WriteLine(jsonstring);

        //Deserialize JSON string back to object
        Userdetails? User1 = JsonSerializer.Deserialize<Userdetails>(jsonstring)!;
        Console.WriteLine("\nAfter Deserialization");
        Console.WriteLine("Id: " + User1.UserId);
        Console.WriteLine("UserName: " + User1.UserName);
        Console.WriteLine("Locaton : " + User1.Location);

    }
}
