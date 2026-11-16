using System;

class Program 
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int d = 2;
        bool primFactor = true;
        while (n > 1)
        {
            int p = 0;
            while (n % d == 0)
            {
                p++;
                n /= d;
            }

            if (p > 0)
            {
                if (!primFactor)
                {
                    Console.Write("x ");
                }
                Console.Write($"{d}^{p} ");
                primFactor = false;
            }

            d++;
        }
    }   
}
