using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int minim = 1;
        int maxim = 1024;
        while (minim < maxim)
        {
            int mijloc = (minim + maxim + 1) / 2;
            Console.WriteLine($"Numarul este mai mare sau egal decat {mijloc}?");
            string raspuns = Console.ReadLine();
            if (raspuns == "da")
            {
                minim = mijloc;
            }
            else
            {
                maxim = mijloc - 1;
            }
        }
        Console.WriteLine($"Numarul tau este: {minim}");
    }
}
