using System;

namespace ConsoleApplication1
{
    class Program
    {
        static void Main()
        {
            int n = int.Parse(Console.ReadLine());
            int k = int.Parse(Console.ReadLine());
            if (n % k == 0)
            {
                Console.WriteLine("Divizibil.");
            }
            else
            {
                Console.WriteLine("Nu se divid.");
            }
        }
    }
}
