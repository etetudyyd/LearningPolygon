namespace CafeApp;

public class Animal
{
    public string Name { get; set; } = "animal";

    public virtual void MakeSound()
    {
        Console.WriteLine("Animal makes a sound.");
    }
    
    
}

public class Dog : Animal
{
    public int Age { get; set; }
    public override void MakeSound()
    {
        Console.WriteLine("Dog says: Woof!");
    }
}

public class Cat : Animal
{
    public int Weight { get; set; }
    public override void MakeSound()
    {
        Console.WriteLine("Cat says: Meow!");
    }
}