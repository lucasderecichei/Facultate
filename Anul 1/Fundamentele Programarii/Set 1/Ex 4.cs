using System;

namespace ConsoleApplication1
{
    class Program
    {
        static void Main()
        {
            int a = int.Parse(Console.ReadLine());
            if ((a % 4 == 0 && a % 100 != 0) || (a % 400 == 0))
            {
                Console.WriteLine("Este an bisect.");
            }
            else
            {
                Console.WriteLine("Nu este an bisect.");
            }
        }
    }
}
