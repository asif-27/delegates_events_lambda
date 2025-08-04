using System;

namespace ConsoleApp1
{
    // ---------- 1. SINGLE DELEGATE ----------
    public delegate void GreetDelegate(string name);

    public class Greeter
    {
        public void SayHello(string name)
        {
            Console.WriteLine($"Hello, {name}!");
        }
    }

    // ---------- 2. MULTICAST DELEGATE ----------
    public delegate void NotifyDelegate(string msg);

    public class Multicast
    {
        public static void MethodA(string msg) => Console.WriteLine($"[🟢 LOG] MethodA received: \"{msg}\" — Logged to system.");
        public static void MethodB(string msg) => Console.WriteLine($"[📧 ALERT] MethodB received: \"{msg}\" — Email sent to admin.");
    }

    // ---------- 3. EVENT HANDLER ----------
    public class FireEventArgs : EventArgs
    {
        public string Location { get; set; }
    }

    public class FireAlarm
    {
        public event EventHandler<FireEventArgs> FireDetected;

        public void Detect(string location)
        {
            Console.WriteLine($"🔥 Fire detected at: {location}");
            FireDetected?.Invoke(this, new FireEventArgs { Location = location });
        }
    }

    public class FireResponder
    {
        public void HandleFire(object sender, FireEventArgs e)
        {
            Console.WriteLine($"🚒 Fire responder moving to: {e.Location}");
        }
    }

    // ---------- 4. LAMBDA EXPRESSIONS ----------
    public class LambdaDemo
    {
        public void Run()
        {
            Console.Write("Enter first number for addition: ");
            int a = int.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            int b = int.Parse(Console.ReadLine());

            Func<int, int, int> add = (x, y) => x + y;
            Console.WriteLine($"Func Add: {a} + {b} = {add(a, b)}");

            Console.Write("Enter a name to greet using Action: ");
            string name = Console.ReadLine();
            Action<string> greet = n => Console.WriteLine($"Action Greet: Hello {n}");
            greet(name);

            Console.Write("Enter a number to check if even (Predicate): ");
            int num = int.Parse(Console.ReadLine());
            Predicate<int> isEven = n => n % 2 == 0;
            Console.WriteLine($"Predicate IsEven({num}): {isEven(num)}");
        }
    }

    // ---------- MAIN ----------
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("✅ SINGLE DELEGATE:");
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();
            GreetDelegate greet = new Greeter().SayHello;
            greet(name);

            Console.WriteLine("\n✅ MULTICAST DELEGATE:");
            Console.Write("Enter a message to broadcast: ");
            string message = Console.ReadLine();
            NotifyDelegate notify = Multicast.MethodA;
            notify += Multicast.MethodB;
            notify(message);

            Console.WriteLine("\n✅ EVENT HANDLER:");
            Console.Write("Enter fire location: ");
            string location = Console.ReadLine();
            FireAlarm alarm = new FireAlarm();
            FireResponder responder = new FireResponder();
            alarm.FireDetected += responder.HandleFire;
            alarm.Detect(location);

            Console.WriteLine("\n✅ LAMBDA EXPRESSIONS:");
            new LambdaDemo().Run();
        }
    }
}
