using System;

namespace ConsoleApplication1
{
    class Program
    {
        static int Main()
        {
            float a = float.Parse(Console.ReadLine());
            float b = float.Parse(Console.ReadLine());
            float c = float.Parse(Console.ReadLine());
            float x1 = 0;
            float x2 = 0;
            float delta = 0;
            if (a == 0)
            {
                x1 = x2 = -c / b;
                Console.WriteLine($"x1 = x2 = {x1}");
            }
            else
            {
                delta = b * b - 4 * a * c;
                if(delta > 0)
                {
                    x1 = (-b + (float)Math.Sqrt(delta)) / (2 * a);
                    x2 = (-b - (float)Math.Sqrt(delta)) / (2 * a);
                    Console.WriteLine($"x1 = {x1}");
                    Console.WriteLine($"x2 = {x2}");
                }
                else if (delta == 0)
                {
                    x1 = x2 = -b / (2 * a);
                    Console.WriteLine($"x1 = x2 = {x1}");
                }
                else
                {
                    float reala = -b / (2 * a);
                    float imaginara = (float)Math.Sqrt(-delta) / (2 * a);
                    Console.WriteLine($"x1 = {reala} + {imaginara}i");
                    Console.WriteLine($"x2 = {reala} - {imaginara}i");
                }
            }
            return 0;
        }
    }
}
