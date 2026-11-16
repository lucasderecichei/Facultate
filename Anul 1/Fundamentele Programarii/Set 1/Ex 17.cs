using System;

class Program 
{
    static void Main()
    {
        int a = int.Parse(Console.ReadLine());
        int b = int.Parse(Console.ReadLine());
        long copieA = a;
        long copieB = b;
        while (b != 0)
        {
            int rest = a % b;
            a = b;
            b = rest;
        }
        int cmmdc = a;
        long cmmmc = (copieA * copieB / a);
        Console.WriteLine(cmmdc);
        Console.WriteLine(cmmmc);
    }
}
