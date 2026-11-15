using System;

namespace ConsoleApplication1
{
    class Program
    {
        static void Main()
        {
            double a = double.Parse(Console.ReadLine());
            double b = double.Parse(Console.ReadLine());
            double c = double.Parse(Console.ReadLine());
            if (a + b > c && a + c > b && b + c > a)
            {
                Console.WriteLine("Da");
            }
            else
            {
                Console.WriteLine("Nu");
            }
        }
    }
}
