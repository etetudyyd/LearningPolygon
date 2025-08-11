namespace CafeApp;

public abstract class AbstractClass
{
    public abstract int Weight { get; set; }
    
    public virtual void Method()
    {
        Console.WriteLine("AbstractClass.Method");
    }
}

public class Class : AbstractClass, IInterface
{
    public override int Weight { get; set; }
    public override void Method()
    {
        Console.WriteLine("Class.Method");
    }
    
    public void Action()
    {
        Console.WriteLine("Class.Action");
    }
}

public interface IInterface
{
    void Action();
}

internal class Program
{
    static void Main(string[] args)
    {
        AbstractClass abstractClass1 = new Class();
        abstractClass1.Method();
        Class class1 = new Class();
        AbstractClass abstractClass = class1;
        abstractClass.Method();
        
        
        Cat cat1 = new Cat();
        cat1.Name = "Murzik";
        Animal animal1 = cat1;
        Console.WriteLine(cat1.Weight);
        
        
        List<Animal> animals = new List<Animal>();
        animals.Add(new Cat());
        animals.Add(new Dog());
        foreach (Animal animal in animals)
        {
            animal.MakeSound();
        }

        Console.WriteLine();
       List<Animal> animals1 = new List<Animal>() { new Cat(), new Dog() };
        foreach (Animal animal in animals1)
        {
            if (animal is Cat cat)
            {
                cat.MakeSound();
            }
          
        }
        
        /*
        Cat cat = new Cat();
        cat.MakeSound();
        Dog dog = new Dog();
        dog.MakeSound();
        Console.WriteLine();
        Animal animal = cat;
        animal.MakeSound();

        Cat cat1 = (Cat)animal;
        cat1.MakeSound();
*/
        /* int c;
         Console.Write(Sum(5, 3, out c) + " ");
         Console.Write(c);
         Console.ReadLine();*/
    }

    static int Sum(int a, int b, out int c)
    {
        c = a * b;
        return a + b;
    }
}


/*namespace CafeApp;
using System;

// Базовый класс уведомления
public class Notification
{
public virtual void Send()
{
    Console.WriteLine("Отправлено общее уведомление");
}
}

// Производный класс — Email уведомление
public class EmailNotification : Notification
{
public override void Send()
{
    Console.WriteLine("Отправлено Email уведомление");
}

public void AddEmailSignature()
{
    Console.WriteLine("Добавлена подпись к Email");
}
}

// Производный класс — SMS уведомление
public class SmsNotification : Notification
{
public override void Send()
{
    Console.WriteLine("Отправлено SMS уведомление");
}
}

// Класс, который генерирует уведомления и события
public class NotificationSender
{
// Делегат для события уведомления
public delegate void NotificationSentHandler(Notification notification);

// Событие, которое вызывается при отправке уведомления
public event NotificationSentHandler NotificationSent;

public void SendNotification(Notification notification)
{
    notification.Send();

    // Вызываем событие
    OnNotificationSent(notification);
}

protected virtual void OnNotificationSent(Notification notification)
{
    NotificationSent?.Invoke(notification);
}
}

class Program
{
static void Main()
{
    var sender = new NotificationSender();

    // Подписка на событие NotificationSent
    sender.NotificationSent += NotificationHandler;

    Notification email = new EmailNotification();
    Notification sms = new SmsNotification();

    // Апкаст — EmailNotification и SmsNotification приводятся к Notification (базовому)
    sender.SendNotification(email);  // Отправлено Email уведомление
    sender.SendNotification(sms);    // Отправлено SMS уведомление

    // Даункаст — Notification → EmailNotification (явно)
    if (email is EmailNotification emailNotif)
    {
        emailNotif.AddEmailSignature();  // Добавлена подпись к Email
    }

    // Небезопасный даункаст с проверкой
    Notification generalNotif = new Notification();

    if (generalNotif is EmailNotification wrongEmail)
    {
        wrongEmail.AddEmailSignature();
    }
    else
    {
        Console.WriteLine("generalNotif не является EmailNotification");
    }
}

// Обработчик события уведомления
static void NotificationHandler(Notification notification)
{
    Console.WriteLine($"[Событие] Уведомление отправлено: {notification.GetType().Name}");
}
}
*/