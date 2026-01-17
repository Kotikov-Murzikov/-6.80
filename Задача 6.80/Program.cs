
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите n: ");
        string n = Console.ReadLine();

        bool h = true;
        for (int i = 1; i < n.Length; i++)
        {
            
            if (n[i] <= n[i - 1])
            {
                h = false;
                break;
            }
            
        }

        Console.WriteLine($"{h}");
    }
}