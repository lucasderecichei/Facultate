using System;

namespace ConsoleApplication1
{
    class Program
    {
        static void Main()
        {
            int n = int.Parse(Console.ReadLine());
            if (n < 2)
            {
                Console.WriteLine("Numarul nu este prim");
                return;
            }
            int result = 0;
            int limit = (int)Math.Sqrt(n);
            for (int i = 2; i <= limit; i++)
            {
                if(n % i == 0)
                {
                    result += i;
                }
            }
            if(result == 0)
            {
                Console.WriteLine("Numarul este prim.");
            }
            else
            {
                Console.WriteLine("Numarul nu este prim.");
            }
        }
    }
}
