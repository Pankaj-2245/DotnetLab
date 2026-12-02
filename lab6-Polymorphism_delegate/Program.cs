//Write a C# program to achieve polymorphism using delegate
namespace lab6_Polymorphism_delegate;

//Declare a delegate
delegate void Operation();

class Addition
{
    public void Calculate()
    {
        int a = 50;
        int b = 30;
        Console.WriteLine("Addition = " + (a + b));
    }
}

class Multiplication
{
    public void Calculate()
    {
        int a = 50;
        int b = 30;
        Console.WriteLine("Multiplication = " + (a * b));
    }
}

class Program
{
    static void Main(string[] args)
    {
        Operation op;
        Addition Add = new Addition();
        Multiplication Mul = new Multiplication();

        //Delegate to addition method
        op = Add.Calculate;
        op();

        //Delegate to mutiplication method
        op = Mul.Calculate;
        op();
    }
}
