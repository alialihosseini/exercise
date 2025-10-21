using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("HELLO.WORLD!");

        Console.WriteLine("Inter Your Firstname :");
        string firstName = Console.ReadLine();

        Console.WriteLine("Inter your lastname :");
        string lastName = Console.ReadLine();

        Console.WriteLine("Inter your phone number :");
        long mobile = Convert.ToInt64(Console.ReadLine());

        Console.WriteLine("Inter your fathers name :");
        string father = Console.ReadLine();

        Console.WriteLine("Inter your age :");
        int age = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Inter your home address :");
        string address = Console.ReadLine();

        Console.WriteLine("Inter your post number :");
        int postal = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Inter your card number :");
        long card = Convert.ToInt64(Console.ReadLine());
    }
}