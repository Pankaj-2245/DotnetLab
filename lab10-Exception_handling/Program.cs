//Write a program to create your own exception when the user gives the subject name than C#.
namespace lab10_Exception_handling;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Lab 10: Done by Pankaj Shah");
        Console.WriteLine("Enter the subject: ");
        var subject = Console.ReadLine()?.ToUpper();

        try
        {
            if (subject != "C#")
            {
                throw new Exception("Only C# is valid ");
            }
            Console.WriteLine("Valid subject: " + subject);



        }
        catch (Exception ex)
        {
            Console.WriteLine($" " + ex.Message);

        }
        finally
        {

        }

    }
}
