using System;

class Program 
{
    static void Main()
    {
        int a = int.Parse(Console.ReadLine());
        int b = int.Parse(Console.ReadLine());
        int c = int.Parse(Console.ReadLine());
        int[] numere = {a, b, c};
        Array.Sort(numere);
        Console.WriteLine(string.Join(" ", numere));
    }
}
