using System;

namespace ConsoleApplication1
{
    class Program
    {
        static void Main()
        {
            long a = long.Parse(Console.ReadLine());
            int k = int.Parse(Console.ReadLine());
            for (int i = 1; i < k; i++)
            {
                a /= 10;
            }
            Console.WriteLine(Math.Abs(a % 10));
        }
    }
}
