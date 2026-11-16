using System;

namespace ConsoleApplication1
{
    class Program
    {
        static void Main()
        {
            int n = int.Parse(Console.ReadLine());
            if (n == 0)
            {
                Console.WriteLine("0");
                return;
            }
            if (n < 0)
            {
                n = Math.Abs(n);
            }
            while (n > 0)
            {
                int ultimaCifra = n % 10;
                Console.Write(ultimaCifra);
                n /= 10;
            }
        }
    }
}
