using System;

class Program 
{
    static void Main()
    {
        int a = int.Parse(Console.ReadLine());
        int b = int.Parse(Console.ReadLine());
        int c = int.Parse(Console.ReadLine());
        int d = int.Parse(Console.ReadLine());
        int e = int.Parse(Console.ReadLine());
        int aux;
        for (int i = 0; i < 4; i++)
        {
            if (a > b) { aux = a; a = b; b = aux; }
            if (b > c) { aux = b; b = c; c = aux; }
            if (c > d) { aux = c; c = d; d = aux; }
            if (d > e) { aux = d; d = e; e = aux; }
        }
        Console.WriteLine($"{a} {b} {c} {d} {e}");
    }
}
