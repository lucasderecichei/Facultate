using System;

namespace ConsoleApplication1
{
    class Program
    {
        static int Main()
        {
            float a = float.Parse(Console.ReadLine());
            float b = float.Parse(Console.ReadLine());
            if (a == 0)
            {
                Console.WriteLine(b == 0 ? "Solutii infinite" : "Fara solutii");
            }
            else
            {
                Console.WriteLine(-b / a);
            }
            return 0;
        }
    }
}
