namespace CafeApp;

public class Singleton
{
    private static readonly Lazy<Singleton> _instance =
        new Lazy<Singleton>(() => new Singleton());

    private Singleton() { }

    public static Singleton Instance => _instance.Value;
    
    public void SayHello()
    {
        Console.WriteLine("Привіт! Я — синглтон.");
    }
}