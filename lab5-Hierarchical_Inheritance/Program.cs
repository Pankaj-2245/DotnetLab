//Write a C# program to illustrate hierarchical inheritance with virtual method

namespace lab5_Hierarchical_Inheritance;

//Base class
class Animal
{

    //virtual method
    public virtual void Sound()
    {
        Console.WriteLine("Animal makes a sound ");
    }
}

//Derived Class 1
class Dog : Animal
{
    public override void Sound()
    {
        Console.WriteLine("Dog Barks...");
    }
}

//Derived class 2
class Cat : Animal
{
    public override void Sound()
    {
        Console.WriteLine("Cat meows.....");
    }
}


//Derived class 3
class Tiger : Animal
{
    public override void Sound()
    {
        Console.WriteLine("Tiger Roars.......");
    }
}


class Program
{
    static void Main(string[] args)
    {
        Animal a;
        a = new Dog();
        a.Sound();

        a = new Cat();
        a.Sound();

        a = new Tiger();
        a.Sound();
    }
}
