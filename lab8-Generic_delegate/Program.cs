
//Write a c# program to add decimal and integer using generic_delegate
namespace lab8_Generic_delegate;


class Program
{
    delegate T AddDelegate<T>(T a, T b);
    static void Main(string[] args)
    {
        Console.WriteLine("Lab 8 by Pankaj Shah");
        AddDelegate<int> intAdd = AddInt;
        Console.WriteLine("Integer Sum = " + intAdd(15, 22));


        AddDelegate<double> decimalAdd = AddDecimal;
        Console.WriteLine("Decimal Sum =" + decimalAdd(10.5, 34.8));
    }

    public static int AddInt(int x, int y)
    {
        return x + y;
    }

    public static double AddDecimal(double x, double y)
    {
        return x + y;
    }
}
