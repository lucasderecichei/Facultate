using System;

namespace ConsoleApplication1
{
    class Program
    {
        static void Main()
        {
            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());
            int aux = a;
            a = b;
            b = aux;
        }
    }
}
