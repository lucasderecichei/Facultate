using System;

namespace ConsoleApplication1
{
    class Program
    {
        static void Main()
        {
            int n = int.Parse(Console.ReadLine());
            int limit = (int)Math.Sqrt(n);
            for (int i = 1; i <= limit; i++)
            {
                if (n % i == 0)
                {
                    Console.WriteLine(i); 
                    if (i != n / i)
                    {
                        Console.WriteLine(n / i);
                    }
                }
            }
        }
    }
}
