using System;

namespace ConsoleApplication1
{
    class Program
    {
        static void Main()
        {
            int n = int.Parse(Console.ReadLine());
            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());
            if (n == 0)
            {
                if (a <= 0 && b >= 0)
                {
                    Console.WriteLine(1);
                }
                else
                {
                    Console.WriteLine(0);
                }

                return;
            }
            n = Math.Abs(n);
            int multipli_b = (int)Math.Floor((double)b / n);
            int multipli_a = (int)Math.Floor((double)(a-1) / n);
            int rezultat = multipli_b - multipli_a;
            Console.WriteLine(rezultat);
        }
    }
}
