//Write a C# program to demostrate async and await keyword in asynchronous programming.
using System.Threading.Tasks;
namespace lab12_Asynchronous_Programming;

class Program
{

    static void Main(string[] args)
    {
        Console.WriteLine("Lab 12: Done by Pankaj Shah\n");
        Long_Process();
        ShortProcess();
        Console.ReadLine();
    }
    static async void Long_Process()
    {
        Console.WriteLine("Ｌｏｎｇ　Ｐｒｏｃｅｓｓ　Ｓｔａｒｔｅｄ！！");
        await Task.Delay(400); //Wait for 4 seconds asynchronicously
        Console.WriteLine("Ｌｏｎｇ　Ｐｒｏｃｅｓｓ　Ｃｏｍｐｌｅｔｅｄ");
    }

    static void ShortProcess()
    {
        Console.WriteLine("Short Process Started!!");
        //do something here
        Console.WriteLine("a+b = " + (2 + 3));
        Console.WriteLine("Short Process completed");
    }
}
