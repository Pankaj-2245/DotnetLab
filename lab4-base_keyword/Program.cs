//Write a C# program to call base class fields, method and constructor using "base" Keyword.


namespace lab4_base_keyword;


class Person
{
    protected string name;
    public Person(string name)
    {
        this.name = name;
        Console.WriteLine("Base Class constructor called!!!");
    }
    public void Display()
    {
        Console.WriteLine("Name: " + name);

    }
}

class Student : Person
{
    int roll;
    public Student(string name, int roll) : base(name)
    {
        this.roll = roll;
        Console.WriteLine("Derived class Constructor called!!!");
    }
    public void Show()
    {
        //Access base class field using base keyword 
        Console.WriteLine("Name(via base): " + base.name);
        base.Display();
        Console.WriteLine("Roll no: " + roll);

    }
}
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the name of student: ");
        var name = Console.ReadLine();
        //Calling base class constructor using base keyword
        Student S = new Student(name!, 21);
        S.Show();

    }
}
