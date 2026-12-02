//Write a C# program to calculate Area and Paint Cost of rectangle using multiple inheritance.

namespace lab3_Multiple_inheritance;

interface IArea  //Interface for Area for multiple inheritance
{
    int CalculateArea(int length, int breadth);
}

interface ICost //Interface for cost for uint area
{
    int CalculatePaintCost(int area);

}



class Rectangle : IArea, ICost
{
    public int CalculateArea(int length, int breadth)
    {
        return length * breadth;
    }

    public int CalculatePaintCost(int area)
    {
        return area * 45;  //Paint cost is 45 (supposed) per unit area

    }



}

class Program
{
    static void Main(string[] args)
    {
        Rectangle recct = new Rectangle(); //object creation


        Console.WriteLine("Enter the length of the rectangle: ");
        int length = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter the breadth of the rectangle: ");
        int breadth = Convert.ToInt32(Console.ReadLine());

        int area = recct.CalculateArea(length, breadth);
        int cost = recct.CalculatePaintCost(area);

        Console.WriteLine("Area of the rectangle: " + area);
        Console.WriteLine("Paint Cost of rectangle: " + cost);


    }
}
